using Microsoft.Data.SqlClient;

namespace FirstDesktopApp.Data;

internal static class Db
{
    // Change this to the exact SQL Server instance shown in SSMS Object Explorer.
    // Common local SQL Express instance: .\SQLEXPRESS

    private const string ConnectionString =
    @"Server=.\SQLEXPRESS;Database=POS;Integrated Security=True;TrustServerCertificate=True;";

    public static SqlConnection CreateConnection() => new SqlConnection(ConnectionString);
}
