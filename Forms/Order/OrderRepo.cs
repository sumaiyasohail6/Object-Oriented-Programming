using FirstDesktopApp.Data;
using FirstDesktopApp.Forms.Order;
using Microsoft.Data.SqlClient;

namespace FirstDesktopApp.Forms.Order;

public class OrderRepo
{
    public int Save(OrderModel order)
    {
        using var connection = Db.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();
        try
        {
            using var header = new SqlCommand(
                "INSERT INTO dbo.[Order] (OrderDate, CustomerId, GrandTotal) OUTPUT INSERTED.Id VALUES (@date,@customer,@total);",
                connection, transaction);
            header.Parameters.AddWithValue("@date", order.OrderDate);
            header.Parameters.AddWithValue("@customer", (object?)order.CustomerId ?? DBNull.Value);
            header.Parameters.AddWithValue("@total", order.GrandTotal);
            int orderId = Convert.ToInt32(header.ExecuteScalar());

            foreach (var item in order.Items)
            {
                using var line = new SqlCommand(
                    "INSERT INTO dbo.OrderItem (OrderId, ProductId, Items, SalePrice, Discount, TotalPrice) VALUES (@order,@product,@items,@price,@discount,@total);",
                    connection, transaction);
                line.Parameters.AddWithValue("@order", orderId);
                line.Parameters.AddWithValue("@product", item.ProductId);
                line.Parameters.AddWithValue("@items", item.Items);
                line.Parameters.AddWithValue("@price", item.SalePrice);
                line.Parameters.AddWithValue("@discount", item.Discount);
                line.Parameters.AddWithValue("@total", item.TotalPrice);
                line.ExecuteNonQuery();
            }
            transaction.Commit();
            return orderId;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }
}
