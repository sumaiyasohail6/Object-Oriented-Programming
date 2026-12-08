using FirstDesktopApp.Forms.Common;
using FirstDesktopApp.Forms.Order;
using FirstDesktopApp.Forms.Product;

namespace FirstDesktopApp;

public partial class InvoiceForm : Form
{
    private readonly ProductService _productService = new();
    private readonly OrderService _orderService = new();
    private readonly List<ProductModel> _products = new();
    private readonly List<OrderItem> _billItems = new();
    private ProductModel? _selectedProduct;

    public InvoiceForm()
    {
        InitializeComponent();
        Load += InvoiceForm_Load;
    }

    private void InvoiceForm_Load(object? sender, EventArgs e)
    {
        try
        {
            _products.Clear();
            _products.AddRange(_productService.GetAllProducts());
            productsGrid.DataSource = null;
            productsGrid.DataSource = _products;
            ConfigureGrid();
        }
        catch (Exception ex)
        {
            Logger.Log(ex);
            MessageBox.Show("Could not load products. Check the SQL Server connection and database tables.\n\n" + ex.Message,
                "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ConfigureGrid()
    {
        productsGrid.ReadOnly = true;
        productsGrid.MultiSelect = false;
        productsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        productsGrid.RowHeadersVisible = false;
        productsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
    }

    private void productsGrid_SelectionChanged(object? sender, EventArgs e)
    {
        if (productsGrid.CurrentRow?.DataBoundItem is not ProductModel product) return;
        _selectedProduct = product;
        productIdText.Text = product.Id.ToString();
        productNameText.Text = product.Name;
        priceText.Text = product.SalePrice.ToString("0.##");
        discountText.Text = product.Discount.ToString("0.##");
        itemsText.Text = "1";
        CalculateCurrentTotal();
    }

    private void liveInput_KeyUp(object? sender, KeyEventArgs e) => CalculateCurrentTotal();

    private void CalculateCurrentTotal()
    {
        try
        {
            decimal price = decimal.Parse(priceText.Text);
            decimal quantity = decimal.Parse(itemsText.Text);
            decimal discount = string.IsNullOrWhiteSpace(discountText.Text) ? 0 : decimal.Parse(discountText.Text);
            if (quantity < 0 || discount < 0) throw new FormatException("Quantity and discount cannot be negative.");
            decimal total = Math.Max(0, price * quantity - discount);
            currentTotalLabel.Text = total.ToString("0.00");
            validationLabel.Text = "";
        }
        catch (FormatException)
        {
            currentTotalLabel.Text = "0.00";
            validationLabel.Text = "Enter valid numbers";
        }
    }

    private void addItemButton_Click(object? sender, EventArgs e)
    {
        try
        {
            if (_selectedProduct == null) throw new InvalidOperationException("Select a product first.");
            decimal quantity = decimal.Parse(itemsText.Text);
            decimal discount = string.IsNullOrWhiteSpace(discountText.Text) ? 0 : decimal.Parse(discountText.Text);
            if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity), "Items must be greater than zero.");
            if (discount < 0) throw new ArgumentOutOfRangeException(nameof(discount), "Discount cannot be negative.");

            _billItems.Add(new OrderItem
            {
                ProductId = _selectedProduct.Id,
                ProductName = _selectedProduct.Name,
                SalePrice = _selectedProduct.SalePrice,
                Items = quantity,
                Discount = discount
            });
            RefreshBill();
            itemsText.Text = "";
            discountText.Text = "0";
            currentTotalLabel.Text = "0.00";
            validationLabel.Text = "";
            productsGrid.Focus();
        }
        catch (Exception ex)
        {
            Logger.Log(ex);
            MessageBox.Show(ex.Message, "Invalid item", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void RefreshBill()
    {
        billGrid.DataSource = null;
        billGrid.DataSource = _billItems.Select(x => new
        {
            x.ProductId,
            x.ProductName,
            SalePrice = x.SalePrice,
            Items = x.Items,
            Discount = x.Discount,
            TotalPrice = x.TotalPrice
        }).ToList();
        billGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grandTotalLabel.Text = _billItems.Sum(x => x.TotalPrice).ToString("0.00");
    }

    private void printBillButton_Click(object? sender, EventArgs e)
    {
        if (_billItems.Count == 0)
        {
            MessageBox.Show("There are no items to print.", "Empty bill");
            return;
        }
        string bill = "SALES INVOICE" + Environment.NewLine +
                      "Date: " + DateTime.Now + Environment.NewLine +
                      "----------------------------------------" + Environment.NewLine;
        foreach (var item in _billItems)
            bill += $"{item.ProductName}  x {item.Items}  = {item.TotalPrice:0.00}{Environment.NewLine}";
        bill += "----------------------------------------" + Environment.NewLine +
                $"Grand Total: {grandTotalLabel.Text}";
        using var preview = new PrintPreviewDialog();
        using var document = new System.Drawing.Printing.PrintDocument();
        document.PrintPage += (_, args) =>
        {
            args.Graphics!.DrawString(bill, new Font("Consolas", 10), Brushes.Black, 40, 40);
        };
        preview.Document = document;
        preview.Width = 900;
        preview.Height = 700;
        preview.ShowDialog(this);
    }

    private void productsGrid_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            itemsText.Focus();
        }
    }

    private void itemsText_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            discountText.Focus();
        }
    }

    private void discountText_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            addItemButton.PerformClick();
        }
    }

    private void saveOrderButton_Click(object? sender, EventArgs e)
    {
        try
        {
            var order = new OrderModel { Items = _billItems.ToList() };
            int id = _orderService.SaveOrder(order);
            MessageBox.Show($"Order #{id} saved successfully.", "Saved");
            _billItems.Clear();
            RefreshBill();
        }
        catch (Exception ex)
        {
            Logger.Log(ex);
            MessageBox.Show("Could not save order. Check the Order and OrderItem tables.\n\n" + ex.Message,
                "Save error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
