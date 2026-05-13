using Supplier.Application.DTOs;

namespace Supplier.Application.Interfaces;

public interface ISupplierService
{
    Task<IEnumerable<SupplierDto>> GetAllAsync();
    Task<SupplierDto?> GetByIdAsync(Guid id);
    Task<SupplierDto> CreateAsync(CreateSupplierDto dto);
    Task<SupplierDto?> UpdateAsync(Guid id, CreateSupplierDto dto);
    Task<bool> DeleteAsync(Guid id);
}
