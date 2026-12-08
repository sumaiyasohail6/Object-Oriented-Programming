using FirstDesktopApp.Forms.Customer;

namespace FirstDesktopApp.Forms.Customer;

public class CustomerService
{
    private readonly CustomerRepo _repo = new();
    public List<CustomerModel> GetAllCustomers() => _repo.GetAll();
}
