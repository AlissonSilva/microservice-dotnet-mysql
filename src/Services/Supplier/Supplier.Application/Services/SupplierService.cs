using Supplier.Application.DTOs;
using Supplier.Application.Interfaces;
using Supplier.Domain.Entities;
using Supplier.Domain.Interfaces;

namespace Supplier.Application.Services;

public class SupplierService : ISupplierService
{
    private readonly ISupplierRepository _repository;

    public SupplierService(ISupplierRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<SupplierDto>> GetAllAsync()
    {
        var suppliers = await _repository.GetAllAsync();
        return suppliers.Select(MapToDto);
    }

    public async Task<SupplierDto?> GetByIdAsync(Guid id)
    {
        var supplier = await _repository.GetByIdAsync(id);
        return supplier is null ? null : MapToDto(supplier);
    }

    public async Task<SupplierDto> CreateAsync(CreateSupplierDto dto)
    {
        var supplier = new SupplierEntity
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Document = dto.Document,
            Email = dto.Email,
            Phone = dto.Phone
        };

        var created = await _repository.CreateAsync(supplier);
        return MapToDto(created);
    }

    public async Task<SupplierDto?> UpdateAsync(Guid id, CreateSupplierDto dto)
    {
        var supplier = await _repository.GetByIdAsync(id);
        if (supplier is null) return null;

        supplier.Name = dto.Name;
        supplier.Document = dto.Document;
        supplier.Email = dto.Email;
        supplier.Phone = dto.Phone;
        supplier.UpdatedAt = DateTime.UtcNow;

        var updated = await _repository.UpdateAsync(supplier);
        return MapToDto(updated);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var supplier = await _repository.GetByIdAsync(id);
        if (supplier is null) return false;
        await _repository.DeleteAsync(id);
        return true;
    }

    private static SupplierDto MapToDto(SupplierEntity entity)
    {
        return new SupplierDto
        {
            Id = entity.Id,
            Name = entity.Name,
            Document = entity.Document,
            Email = entity.Email,
            Phone = entity.Phone,
            IsActive = entity.IsActive,
            CreatedAt = entity.CreatedAt,
            Products = entity.Products.Select(p => new SupplierProductDto
            {
                Id = p.Id,
                Name = p.Name,
                CostPrice = p.CostPrice,
                AvailableQuantity = p.AvailableQuantity
            }).ToList()
        };
    }
}
