# FirstDesktopApp — .NET 10 Windows Forms

This is a starter implementation of the sales/invoice desktop application described in the supplied three video summaries and screenshots.

## Requirements
- Windows
- Visual Studio 2026 with the **.NET desktop development** workload
- .NET 10 SDK
- SQL Server / SQL Server Express
- SQL Server Management Studio (SSMS)

## 1. Create the database
1. Open SSMS and connect to your SQL Server instance.
2. Open `Database/POS_Setup.sql`.
3. Execute the complete script. It creates the `POS` database, product/customer/order tables and sample products.
4. If you already have a `POS` database and `dbo.product`, inspect the schema first. The application expects columns `Id`, `Name`, `SalePrice`, `PurchasePrice`, and `Discount`.

## 2. Set your SQL Server connection
Open `Data/Db.cs` and change `ConnectionString` if needed. For example:
- Local SQL Express: `Server=.\\SQLEXPRESS;Database=POS;Integrated Security=True;TrustServerCertificate=True;`
- Your own instance: replace `.\\SQLEXPRESS` with the server name shown in SSMS.

Windows authentication is configured. If your SQL Server uses SQL authentication, change the connection string accordingly.

## 3. Open and run
1. Open `FirstDesktopApp.csproj` in Visual Studio 2026.
2. Allow NuGet restore.
3. Build the solution.
4. Press Ctrl+F5.

## Included
- `Home` landing form
- `InvoiceForm` product list, selection, live item/discount calculation, bill grid, grand total, print preview and order save
- Product, Customer and Order model/repository/service classes
- `Logger` appends errors to `log.txt`
- SQL setup script

## Notes and scope
The screenshots show the product table and an invoice form. The three supplied transcripts are summaries, not complete source-code transcripts. Therefore this is a functional reconstruction of the described workflow, not a byte-for-byte copy of the instructor's original project. Customer maintenance screens, product editing, customer selection in the invoice, and the instructor's exact visual styling/code are not specified in the supplied material and are not claimed as exact replicas.

The project uses programmatically initialized WinForms controls in `*.Designer.cs`; those files are included so Visual Studio can open the forms in the designer. If you change control layout, use the Visual Studio Windows Forms Designer or edit the corresponding designer file carefully.

## Product layers
- `Forms/Product/ProductModel.cs` — product data model
- `Forms/Product/ProductRepo.cs` — repository abstraction
- `Forms/Product/ProductRepoDB.cs` — SQL Server data-access implementation
- `Forms/Product/ProductService.cs` — service/business layer used by the invoice form
