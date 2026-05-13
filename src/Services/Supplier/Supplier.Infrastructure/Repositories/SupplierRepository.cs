using Microsoft.EntityFrameworkCore;
using Supplier.Domain.Entities;
using Supplier.Domain.Interfaces;
using Supplier.Infrastructure.Data;

namespace Supplier.Infrastructure.Repositories;

public class SupplierRepository : ISupplierRepository
{
    private readonly SupplierDbContext _context;

    public SupplierRepository(SupplierDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<SupplierEntity>> GetAllAsync()
    {
        return await _context.Suppliers
            .Include(s => s.Products)
            .AsNoTracking()
            .OrderBy(s => s.Name)
            .ToListAsync();
    }

    public async Task<SupplierEntity?> GetByIdAsync(Guid id)
    {
        return await _context.Suppliers
            .Include(s => s.Products)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<SupplierEntity> CreateAsync(SupplierEntity supplier)
    {
        _context.Suppliers.Add(supplier);
        await _context.SaveChangesAsync();
        return supplier;
    }

    public async Task<SupplierEntity> UpdateAsync(SupplierEntity supplier)
    {
        _context.Suppliers.Update(supplier);
        await _context.SaveChangesAsync();
        return supplier;
    }

    public async Task DeleteAsync(Guid id)
    {
        var supplier = await _context.Suppliers.FindAsync(id);
        if (supplier is not null)
        {
            _context.Suppliers.Remove(supplier);
            await _context.SaveChangesAsync();
        }
    }
}
