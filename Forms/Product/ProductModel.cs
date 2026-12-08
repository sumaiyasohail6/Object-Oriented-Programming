namespace FirstDesktopApp.Forms.Product;

public class ProductModel
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal SalePrice { get; set; }
    public decimal PurchasePrice { get; set; }
    public decimal Discount { get; set; }
}
