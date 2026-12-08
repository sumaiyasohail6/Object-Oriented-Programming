namespace FirstDesktopApp;

partial class Home
{
    private System.ComponentModel.IContainer? components = null;
    private Label titleLabel = null!;
    private Button openInvoiceButton = null!;
    private Button exitButton = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        titleLabel = new Label();
        openInvoiceButton = new Button();
        exitButton = new Button();
        SuspendLayout();
        titleLabel.AutoSize = true;
        titleLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        titleLabel.Location = new Point(36, 28);
        titleLabel.Text = "Sales Management System";
        openInvoiceButton.Location = new Point(42, 105);
        openInvoiceButton.Size = new Size(220, 48);
        openInvoiceButton.Text = "Open Sales / Invoice";
        openInvoiceButton.UseVisualStyleBackColor = true;
        openInvoiceButton.Click += openInvoiceButton_Click;
        exitButton.Location = new Point(42, 170);
        exitButton.Size = new Size(220, 40);
        exitButton.Text = "Exit";
        exitButton.UseVisualStyleBackColor = true;
        exitButton.Click += exitButton_Click;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(540, 270);
        Controls.Add(titleLabel);
        Controls.Add(openInvoiceButton);
        Controls.Add(exitButton);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "FirstDesktopApp - Home";
        ResumeLayout(false);
        PerformLayout();
    }
}
