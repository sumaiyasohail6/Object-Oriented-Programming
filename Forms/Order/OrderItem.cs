namespace FirstDesktopApp.Forms.Order;

public class OrderItem
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = "";
    public decimal SalePrice { get; set; }
    public decimal Items { get; set; }
    public decimal Discount { get; set; }
    public decimal TotalPrice => Math.Max(0, SalePrice * Items - Discount);
}
