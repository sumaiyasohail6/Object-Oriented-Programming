namespace FirstDesktopApp;

public partial class Home : Form
{
    public Home()
    {
        InitializeComponent();
    }

    private void openInvoiceButton_Click(object? sender, EventArgs e)
    {
        using var form = new InvoiceForm();
        form.ShowDialog(this);
    }

    private void exitButton_Click(object? sender, EventArgs e) => Close();
}
