namespace Cart.API.Models;

public class CustomerCart
{
    public string CustomerId { get; set; } = string.Empty;
    public List<CartItem> Items { get; set; } = new();
    public decimal Total => Items.Sum(i => i.UnitPrice * i.Quantity);
}
