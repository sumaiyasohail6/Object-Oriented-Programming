using FirstDesktopApp.Data;
using Microsoft.Data.SqlClient;

namespace FirstDesktopApp.Forms.Product;

/// <summary>
/// SQL Server implementation of the product repository.
/// </summary>
public sealed class ProductRepoDB : ProductRepo
{
    public override List<ProductModel> GetAll()
    {
        var products = new List<ProductModel>();

        using var connection = Db.CreateConnection();
        using var command = new SqlCommand(
            @"SELECT Id, Name, SalePrice, PurchasePrice, Discount
              FROM dbo.product
              ORDER BY Id;", connection);

        connection.Open();

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            products.Add(new ProductModel
            {
                Id = Convert.ToInt32(reader["Id"]),
                Name = Convert.ToString(reader["Name"]) ?? string.Empty,
                SalePrice = reader["SalePrice"] == DBNull.Value
                    ? 0m : Convert.ToDecimal(reader["SalePrice"]),
                PurchasePrice = reader["PurchasePrice"] == DBNull.Value
                    ? 0m : Convert.ToDecimal(reader["PurchasePrice"]),
                Discount = reader["Discount"] == DBNull.Value
                    ? 0m : Convert.ToDecimal(reader["Discount"])
            });
        }

        return products;
    }
}
