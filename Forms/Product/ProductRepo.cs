using FirstDesktopApp.Forms.Product;

namespace FirstDesktopApp.Forms.Product;

/// <summary>
/// Product repository contract/base layer. Concrete storage logic belongs in ProductRepoDB.
/// </summary>
public abstract class ProductRepo
{
    public abstract List<ProductModel> GetAll();
}
