using FirstDesktopApp.Data;
using FirstDesktopApp.Forms.Customer;
using Microsoft.Data.SqlClient;

namespace FirstDesktopApp.Forms.Customer;

public class CustomerRepo
{
    public List<CustomerModel> GetAll()
    {
        var result = new List<CustomerModel>();
        using var connection = Db.CreateConnection();
        using var command = new SqlCommand(
            "SELECT Id, Name, Phone, Address FROM dbo.customer ORDER BY Id;", connection);
        connection.Open();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            result.Add(new CustomerModel
            {
                Id = Convert.ToInt32(reader["Id"]),
                Name = Convert.ToString(reader["Name"]) ?? "",
                Phone = Convert.ToString(reader["Phone"]) ?? "",
                Address = Convert.ToString(reader["Address"]) ?? ""
            });
        }
        return result;
    }
}
