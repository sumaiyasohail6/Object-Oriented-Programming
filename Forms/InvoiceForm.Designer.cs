namespace FirstDesktopApp;

partial class InvoiceForm
{
    private System.ComponentModel.IContainer? components = null;
    private DataGridView productsGrid = null!;
    private DataGridView billGrid = null!;
    private TextBox productIdText = null!;
    private TextBox productNameText = null!;
    private TextBox priceText = null!;
    private TextBox itemsText = null!;
    private TextBox discountText = null!;
    private Label currentTotalLabel = null!;
    private Label grandTotalLabel = null!;
    private Label validationLabel = null!;
    private Button addItemButton = null!;
    private Button printBillButton = null!;
    private Button saveOrderButton = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        productsGrid = new DataGridView();
        billGrid = new DataGridView();
        productIdText = new TextBox();
        productNameText = new TextBox();
        priceText = new TextBox();
        itemsText = new TextBox();
        discountText = new TextBox();
        currentTotalLabel = new Label();
        grandTotalLabel = new Label();
        validationLabel = new Label();
        addItemButton = new Button();
        printBillButton = new Button();
        saveOrderButton = new Button();
        var productsLabel = new Label();
        var billLabel = new Label();
        var idLabel = new Label();
        var nameLabel = new Label();
        var priceLabel = new Label();
        var itemsLabel = new Label();
        var discountLabel = new Label();
        var totalLabel = new Label();
        ((System.ComponentModel.ISupportInitialize)productsGrid).BeginInit();
        ((System.ComponentModel.ISupportInitialize)billGrid).BeginInit();
        SuspendLayout();

        productsLabel.Text = "All Products";
        productsLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        productsLabel.Location = new Point(18, 15);
        productsLabel.AutoSize = true;
        productsGrid.Location = new Point(18, 48);
        productsGrid.Size = new Size(430, 560);
        productsGrid.SelectionChanged += productsGrid_SelectionChanged;
        productsGrid.KeyDown += productsGrid_KeyDown;

        idLabel.Text = "Product Id"; idLabel.Location = new Point(475, 20); idLabel.AutoSize = true;
        productIdText.Location = new Point(475, 43); productIdText.Width = 100; productIdText.ReadOnly = true;
        nameLabel.Text = "Product"; nameLabel.Location = new Point(590, 20); nameLabel.AutoSize = true;
        productNameText.Location = new Point(590, 43); productNameText.Width = 190; productNameText.ReadOnly = true;
        priceLabel.Text = "Sale Price"; priceLabel.Location = new Point(795, 20); priceLabel.AutoSize = true;
        priceText.Location = new Point(795, 43); priceText.Width = 110; priceText.ReadOnly = true;

        itemsLabel.Text = "Items"; itemsLabel.Location = new Point(475, 90); itemsLabel.AutoSize = true;
        itemsText.Location = new Point(475, 113); itemsText.Width = 130; itemsText.KeyUp += liveInput_KeyUp; itemsText.KeyDown += itemsText_KeyDown;
        discountLabel.Text = "Discount"; discountLabel.Location = new Point(625, 90); discountLabel.AutoSize = true;
        discountText.Location = new Point(625, 113); discountText.Width = 130; discountText.Text = "0"; discountText.KeyUp += liveInput_KeyUp; discountText.KeyDown += discountText_KeyDown;
        totalLabel.Text = "Total"; totalLabel.Location = new Point(780, 90); totalLabel.AutoSize = true;
        currentTotalLabel.Text = "0.00"; currentTotalLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold); currentTotalLabel.Location = new Point(780, 113); currentTotalLabel.AutoSize = true;
        validationLabel.ForeColor = Color.Firebrick; validationLabel.Location = new Point(475, 145); validationLabel.AutoSize = true;

        addItemButton.Text = "Add Item"; addItemButton.Location = new Point(820, 145); addItemButton.Size = new Size(95, 32); addItemButton.Click += addItemButton_Click;
        billLabel.Text = "Current Bill"; billLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold); billLabel.Location = new Point(475, 195); billLabel.AutoSize = true;
        billGrid.Location = new Point(475, 228); billGrid.Size = new Size(650, 300); billGrid.ReadOnly = true; billGrid.AllowUserToAddRows = false; billGrid.RowHeadersVisible = false;
        var grandLabel = new Label { Text = "G. Total", Font = new Font("Segoe UI", 12F, FontStyle.Bold), Location = new Point(475, 550), AutoSize = true };
        grandTotalLabel.Text = "0.00"; grandTotalLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold); grandTotalLabel.Location = new Point(565, 550); grandTotalLabel.AutoSize = true;
        saveOrderButton.Text = "Save Order"; saveOrderButton.Location = new Point(805, 545); saveOrderButton.Size = new Size(105, 36); saveOrderButton.Click += saveOrderButton_Click;
        printBillButton.Text = "Print Bill"; printBillButton.Location = new Point(1015, 545); printBillButton.Size = new Size(105, 36); printBillButton.Click += printBillButton_Click;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1150, 630);
        Controls.AddRange(new Control[] { productsLabel, productsGrid, idLabel, productIdText, nameLabel, productNameText,
            priceLabel, priceText, itemsLabel, itemsText, discountLabel, discountText, totalLabel, currentTotalLabel,
            validationLabel, addItemButton, billLabel, billGrid, grandLabel, grandTotalLabel, saveOrderButton, printBillButton });
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Add Sale / Invoice";
        ((System.ComponentModel.ISupportInitialize)productsGrid).EndInit();
        ((System.ComponentModel.ISupportInitialize)billGrid).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
