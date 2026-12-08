namespace FirstDesktopApp.Forms.Product;

/// <summary>
/// Business/service layer for product operations.
/// </summary>
public sealed class ProductService
{
    private readonly ProductRepo _repository;

    public ProductService() : this(new ProductRepoDB())
    {
    }

    public ProductService(ProductRepo repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public List<ProductModel> GetAllProducts()
    {
        return _repository.GetAll();
    }
}
