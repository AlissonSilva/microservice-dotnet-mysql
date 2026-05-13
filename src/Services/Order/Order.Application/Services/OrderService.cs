using EventBus.Abstractions;
using Order.Application.DTOs;
using Order.Application.IntegrationEvents;
using Order.Application.Interfaces;
using Order.Domain.Entities;
using Order.Domain.Enums;
using Order.Domain.Interfaces;

namespace Order.Application.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _repository;
    private readonly IEventBus _eventBus;

    public OrderService(IOrderRepository repository, IEventBus eventBus)
    {
        _repository = repository;
        _eventBus = eventBus;
    }

    public async Task<IEnumerable<OrderDto>> GetAllAsync()
    {
        var orders = await _repository.GetAllAsync();
        return orders.Select(MapToDto);
    }

    public async Task<IEnumerable<OrderDto>> GetByCustomerIdAsync(string customerId)
    {
        var orders = await _repository.GetByCustomerIdAsync(customerId);
        return orders.Select(MapToDto);
    }

    public async Task<OrderDto?> GetByIdAsync(Guid id)
    {
        var order = await _repository.GetByIdAsync(id);
        return order is null ? null : MapToDto(order);
    }

    public async Task<OrderDto> CreateAsync(CreateOrderDto dto)
    {
        var order = new OrderEntity
        {
            Id = Guid.NewGuid(),
            CustomerId = dto.CustomerId,
            Status = OrderStatus.Pending,
            Items = dto.Items.Select(i => new OrderItem
            {
                Id = Guid.NewGuid(),
                ProductId = i.ProductId,
                ProductName = i.ProductName,
                UnitPrice = i.UnitPrice,
                Quantity = i.Quantity
            }).ToList()
        };

        var created = await _repository.CreateAsync(order);

        var @event = new OrderCreatedEvent
        {
            OrderId = created.Id,
            CustomerId = created.CustomerId,
            Total = created.Total,
            ItemCount = created.Items.Count
        };

        try { _eventBus.Publish(@event); }
        catch { /* RabbitMQ may be unavailable */ }

        return MapToDto(created);
    }

    public async Task<OrderDto?> UpdateStatusAsync(Guid id, int status)
    {
        var order = await _repository.GetByIdAsync(id);
        if (order is null) return null;

        order.Status = (OrderStatus)status;
        order.UpdatedAt = DateTime.UtcNow;

        var updated = await _repository.UpdateAsync(order);
        return MapToDto(updated);
    }

    private static OrderDto MapToDto(OrderEntity order)
    {
        return new OrderDto
        {
            Id = order.Id,
            CustomerId = order.CustomerId,
            Status = order.Status,
            CreatedAt = order.CreatedAt,
            UpdatedAt = order.UpdatedAt,
            Total = order.Total,
            Items = order.Items.Select(i => new OrderItemDto
            {
                Id = i.Id,
                ProductId = i.ProductId,
                ProductName = i.ProductName,
                UnitPrice = i.UnitPrice,
                Quantity = i.Quantity,
                Total = i.Total
            }).ToList()
        };
    }
}
