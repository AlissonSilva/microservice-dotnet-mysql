using Supplier.Domain.Entities;

namespace Supplier.Domain.Interfaces;

public interface ISupplierRepository
{
    Task<IEnumerable<SupplierEntity>> GetAllAsync();
    Task<SupplierEntity?> GetByIdAsync(Guid id);
    Task<SupplierEntity> CreateAsync(SupplierEntity supplier);
    Task<SupplierEntity> UpdateAsync(SupplierEntity supplier);
    Task DeleteAsync(Guid id);
}
