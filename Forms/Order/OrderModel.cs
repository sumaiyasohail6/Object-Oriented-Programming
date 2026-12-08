namespace FirstDesktopApp.Forms.Order;

public class OrderModel
{
    public int Id { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.Now;
    public int? CustomerId { get; set; }
    public decimal GrandTotal { get; set; }
    public List<OrderItem> Items { get; set; } = new();
}
