Store — Desktop Inventory Management Application (C#, WinForms)

A desktop application (WinForms, .NET 8) for managing a small store: catalog of food/non-food products, shopping cart, PDF invoicing, user accounts, and barcode generation/scanning.

## Screenshots

· ![Login screen](docs/screenshots/login.png)
· ![Product list](docs/screenshots/produse.png)
· ![Shopping cart](docs/screenshots/cos.png)
· ![Barcode generation](docs/screenshots/cod-bare.png)

## Features

- **Authentication**: log in with an existing account or create a new one (default role "user"); the admin account has additional product management rights.
- **Product catalog**: food and non-food products, each with its own stock quantity and expiration date/warranty.
- **Initial product list**: a few sample products are added automatically on first launch. These are added only once in the database's lifetime (even if you later delete them all, they won't be re-added).
- **Shopping cart**: add and remove products, with automatic limiting to the actual available stock (also accounting for what's already in the cart).
- **Order completion**: when an order is placed, the stock in the database decreases by the ordered quantity; products left with zero stock are automatically removed from the list.
- **PDF invoice**: an invoice for the current order can be saved as a PDF.
- **Administrator account**: can add and remove products from the catalog.
- **Barcode**: generate and save a barcode (EAN-8 or EAN-13) for a selected product; scan/read an imported image.
- **Log out**: returns to the login screen without closing the application; warns if there are still unordered products in the cart.

## Known limitation: EAN-13 scanning

EAN-13 codes can be generated and saved as an image ("Products" tab → select product → "EAN-13" → "Save"), but reading/scanning them back in from the "Barcode" tab does not currently work correctly.

Scanning works reliably only for EAN-8 codes: generate them, save them from the "Products" tab, then import and scan them from the "Barcode" tab.

## Tech stack

- C# / .NET 8 (net8.0-windows), WinForms (UseWindowsForms)
- Visual Studio project (.sln / .csproj)
- Database: SQL Server, accessed via System.Data.SqlClient; schema (users, products, app_settings) created automatically on first launch
- PDF generation: iText / iText7 (invoices)
- Barcode: EAN-8 and EAN-13 encoding/decoding written manually (no external library), rendered directly onto a PictureBox

## Running locally

1. Open `WinFormsApp1.sln` in Visual Studio 2022 (requires the .NET 8 SDK and the .NET desktop development workload).
2. Make sure you have a local SQL Server instance accessible (see below).
3. Build & Run (F5). On first launch, the database, tables, sample products, and a default administrator account are created automatically.

## Database configuration

By default, the application connects to a local SQL Server instance:

```
Data Source=localhost\SQLEXPRESS;Initial Catalog=test;Integrated Security=True;Encrypt=False
```

To use a different server, update the `MasterConnectionString` and `ConnectionString` values in `DbInitializer.cs`.

## Technical decisions worth noting

- The product seeding uses a persistent flag (`app_settings`) rather than the current row count in the table — otherwise, manually deleting all products would trigger the sample list to be re-added on the next startup.
- Cart stock is validated against actual stock minus what's already in the cart, both when populating the quantity dropdown and defensively on "Add to cart" click — this prevents adding a quantity larger than what's in stock.
- When an order is completed, products left with zero quantity are deleted from the `products` table (not just updated to 0), in a single batched UPDATE + DELETE per product code.
- An account created via "Create new account" always receives the "user" role, regardless of what the form might send — the role isn't an editable field in the UI, it's enforced directly in the SQL query.
- Barcode generation draws bars directly onto a PictureBox (no external library), and saving uses `DrawToBitmap` on that control — any visual decoration added to that control (border, padding) gets saved into the image too and can desync later reading, which assumes pixels aligned exactly to (0,0).
- Logout vs. closing the application: the main window (`Form1`) is hidden, not closed, on login; `Form2` sets a `LoggedOut` flag before closing itself on logout, so that `Form1` knows to reopen instead of shutting down the whole application (different behavior from closing the main window directly, which does stop the application).

## Project structure

```
PROIECT C#/
  README.md
  WinFormsApp1/
    WinFormsApp1.sln                 -> Visual Studio solution
    WinFormsApp1/
      Program.cs                     -> Main() -> starts Form1
      Form1.cs / Form1.Designer.cs   -> login screen
      RegisterForm.cs                -> new account creation (role "user")
      Form2.cs / Form2.Designer.cs   -> main window: products,
                                         shopping cart, barcode
      AddProductForm.cs              -> add new product (admin)
      DbInitializer.cs               -> database/table creation + seeding
      Stocuri.cs                     -> read/update stock from DB
      Produse.cs                     -> Produs, Produs_alimentar,
                                         Produs_nealimentar, cod_bare
                                         (EAN-8/EAN-13 encoding/decoding)
      User.cs                        -> Client (logged-in user + their cart)
      Factura.cs                     -> PDF invoice generation (iText)
      WinFormsApp1.csproj(.user)     -> project configuration
```
