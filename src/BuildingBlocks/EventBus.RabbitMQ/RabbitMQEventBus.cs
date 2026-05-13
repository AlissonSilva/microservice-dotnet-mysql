using System.Text;
using System.Text.Json;
using EventBus.Abstractions;
using EventBus.Events;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace EventBus.RabbitMQ;

public class RabbitMQEventBus : IEventBus, IDisposable
{
    private const string ExchangeName = "microservice_event_bus";

    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<RabbitMQEventBus> _logger;
    private readonly IConnection _connection;
    private readonly IModel _channel;
    private readonly string _queueName;
    private readonly Dictionary<string, List<Type>> _handlers = new();
    private readonly Dictionary<string, Type> _eventTypes = new();

    public RabbitMQEventBus(
        IServiceProvider serviceProvider,
        ILogger<RabbitMQEventBus> logger,
        string hostName = "localhost",
        string queueName = "")
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
        _queueName = queueName;

        var factory = new ConnectionFactory
        {
            HostName = hostName,
            DispatchConsumersAsync = true
        };

        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();
        _channel.ExchangeDeclare(ExchangeName, ExchangeType.Direct);

        if (!string.IsNullOrEmpty(_queueName))
        {
            _channel.QueueDeclare(_queueName, durable: true, exclusive: false, autoDelete: false);
        }
    }

    public void Publish(IntegrationEvent @event)
    {
        var eventName = @event.GetType().Name;
        var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(@event, @event.GetType()));

        var properties = _channel.CreateBasicProperties();
        properties.Persistent = true;

        _channel.BasicPublish(
            exchange: ExchangeName,
            routingKey: eventName,
            basicProperties: properties,
            body: body);

        _logger.LogInformation("Evento publicado: {EventName} - Id: {EventId}", eventName, @event.Id);
    }

    public void Subscribe<TEvent, THandler>()
        where TEvent : IntegrationEvent
        where THandler : IIntegrationEventHandler<TEvent>
    {
        var eventName = typeof(TEvent).Name;

        if (!_handlers.ContainsKey(eventName))
        {
            _handlers[eventName] = new List<Type>();

            _channel.QueueBind(_queueName, ExchangeName, eventName);
        }

        _handlers[eventName].Add(typeof(THandler));
        _eventTypes[eventName] = typeof(TEvent);

        StartConsumer();

        _logger.LogInformation("Inscrito no evento {EventName} com handler {HandlerName}",
            eventName, typeof(THandler).Name);
    }

    private void StartConsumer()
    {
        var consumer = new AsyncEventingBasicConsumer(_channel);

        consumer.Received += async (_, ea) =>
        {
            var eventName = ea.RoutingKey;
            var message = Encoding.UTF8.GetString(ea.Body.ToArray());

            await ProcessEvent(eventName, message);

            _channel.BasicAck(ea.DeliveryTag, multiple: false);
        };

        _channel.BasicConsume(_queueName, autoAck: false, consumer: consumer);
    }

    private async Task ProcessEvent(string eventName, string message)
    {
        if (!_handlers.TryGetValue(eventName, out var handlerTypes))
            return;

        using var scope = _serviceProvider.CreateScope();
        var eventType = _eventTypes[eventName];
        var @event = JsonSerializer.Deserialize(message, eventType);

        foreach (var handlerType in handlerTypes)
        {
            var handler = scope.ServiceProvider.GetService(handlerType);
            if (handler is null) continue;

            var concreteType = typeof(IIntegrationEventHandler<>).MakeGenericType(eventType);
            var method = concreteType.GetMethod("HandleAsync");
            if (method is not null)
            {
                await (Task)method.Invoke(handler, new[] { @event })!;
            }
        }
    }

    public void Dispose()
    {
        _channel?.Dispose();
        _connection?.Dispose();
    }
}
