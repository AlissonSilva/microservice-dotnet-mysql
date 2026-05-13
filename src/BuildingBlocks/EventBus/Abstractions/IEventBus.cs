using EventBus.Events;

namespace EventBus.Abstractions;

public interface IEventBus
{
    void Publish(IntegrationEvent @event);
    void Subscribe<TEvent, THandler>()
        where TEvent : IntegrationEvent
        where THandler : IIntegrationEventHandler<TEvent>;
}
