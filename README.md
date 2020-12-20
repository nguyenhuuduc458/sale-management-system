# Sale Management (Quản Lý Bán Hàng)

A sales management system built with C# and .NET Framework 4.6. It has two apps that share one SQL Server database:

- **QuanLyBanHang_Admin**: a WinForms back-office app for staff.
- **QuanLyBanHang_Client**: an ASP.NET MVC website where customers shop online.

## Features

### Admin (WinForms)
- **Products**: add, edit and delete products and product types.
- **Combos**: group products into combos. A combo gets a 10% discount on its total price.
- **Invoices**: view orders and update their status.
- **Stock statistics**: track stock levels from the stock log.

### Client (ASP.NET MVC)
- Register, log in and log out.
- Browse products and combos, filter by category, and view details.
- Shopping cart: add, update and remove items, then check out.
- Order history with invoice details.

## Architecture

```
QuanLyBanHang/
├── QuanLyBanHang_Admin/    WinForms admin app (Bunifu UI)
├── QuanLyBanHang_Client/   ASP.NET MVC web shop
├── Service/                Business logic layer
└── Repository/             Data access: Entity Framework 6 (database first), repositories, view models
SaleManagement.sql          Database schema and sample data
```

The layers depend on each other in one direction: **UI → Service → Repository → SQL Server**.

Database tables: `ProductType`, `Product`, `Combo`, `Combo_Product`, `Customer`, `Employee`, `Invoice`, `InvoiceDetail_Product`, `InvoiceDetail_Combo`, `StockLog`.

## Tech stack

- C#, .NET Framework 4.6
- ASP.NET MVC 5, Razor
- WinForms with the Bunifu UI library
- Entity Framework 6.1.3 (database first)
- SQL Server

## Getting started

1. Clone the repository:
   ```bash
   git clone https://github.com/nguyenhuuduc458/quanlybanhang.git
   ```
2. Run `SaleManagement.sql` in SQL Server Management Studio to create the database.
3. Open `QuanLyBanHang/QuanLyBanHang.sln` in Visual Studio 2019.
4. Update the `SaleManagementEntities` connection string in `Web.config` (Client) and `App.config` (Admin) to point to your SQL Server.
5. Restore NuGet packages, then set `QuanLyBanHang_Admin` or `QuanLyBanHang_Client` as the startup project and run it.

## Git flow

1. Start from the develop branch: `git checkout develop`
2. Create a feature branch: `git checkout -b feature/{feature_name}`
3. When the feature is done, merge it into develop with `git merge --no-ff feature/{feature_name}` to keep the branch history.
4. Delete the old branch: `git branch -d feature/{feature_name}`
5. Push: `git push origin develop`

## Team

- Nguyễn Hữu Đức
- Mạc Vĩ Hào
- Phạm Minh Hiển
- Trần Tiến

## License

[MIT](LICENSE) © 2020 Nguyễn Hữu Đức
