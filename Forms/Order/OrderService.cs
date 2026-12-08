using FirstDesktopApp.Forms.Order;

namespace FirstDesktopApp.Forms.Order;

public class OrderService
{
    private readonly OrderRepo _repo = new();
    public int SaveOrder(OrderModel order)
    {
        if (order.Items.Count == 0) throw new InvalidOperationException("Add at least one item before saving.");
        order.GrandTotal = order.Items.Sum(item => item.TotalPrice);
        return _repo.Save(order);
    }
}
