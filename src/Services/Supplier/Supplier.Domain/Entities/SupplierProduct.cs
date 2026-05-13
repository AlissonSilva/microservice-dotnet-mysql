namespace Supplier.Domain.Entities;

public class SupplierProduct
{
    public Guid Id { get; set; }
    public Guid SupplierId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal CostPrice { get; set; }
    public int AvailableQuantity { get; set; }
}
