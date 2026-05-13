using Order.Domain.Entities;

namespace Order.Domain.Interfaces;

public interface IOrderRepository
{
    Task<IEnumerable<OrderEntity>> GetAllAsync();
    Task<IEnumerable<OrderEntity>> GetByCustomerIdAsync(string customerId);
    Task<OrderEntity?> GetByIdAsync(Guid id);
    Task<OrderEntity> CreateAsync(OrderEntity order);
    Task<OrderEntity> UpdateAsync(OrderEntity order);
}
