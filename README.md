# 🛒 SHOPING — Modern Full-Stack E-Commerce Platform

[![Live Demo](https://img.shields.io/badge/Live_Demo-Online-success?style=for-the-badge&logo=googlechrome&logoColor=white)](https://lubna-shopping.runasp.net)
[![.NET 9](https://img.shields.io/badge/.NET-9.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-MVC-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/apps/aspnet)
[![EF Core](https://img.shields.io/badge/Entity_Framework-Core_9.0-512BD4?style=for-the-badge&logo=nuget&logoColor=white)](https://learn.microsoft.com/ef/core/)
[![Database](https://img.shields.io/badge/Database-SQL_Server_%26_SQLite-CC292B?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)](https://www.microsoft.com/sql-server)
[![Bootstrap 5.3](https://img.shields.io/badge/UI_Design-Bootstrap_5.3_|_Glassmorphism-7952B3?style=for-the-badge&logo=bootstrap&logoColor=white)](https://getbootstrap.com/)
[![License](https://img.shields.io/badge/License-MIT-green?style=for-the-badge)](LICENSE)

A high-performance, enterprise-grade **Full-Stack E-Commerce Web Application** engineered with **ASP.NET Core 9 MVC**, **Entity Framework Core**, **MS SQL Server / SQLite**, and **ASP.NET Core Identity**. Built following **Clean Architecture (3-Tier)** principles and the **Repository & Unit of Work Patterns** for high scalability, maintainability, and security.

> 🌐 **Live Demo Website:** [https://lubna-shopping.runasp.net](https://lubna-shopping.runasp.net)

---

## 🔑 Demo Credentials (Quick Testing)

Use the pre-seeded credentials below to test both the customer shopping flow and the administrative management portal:

| Role | Email | Password | Access Level |
| :--- | :--- | :--- | :--- |
| **👑 Administrator** | `admin@shoping.com` | `Admin@123` | Storefront + `/Admin` Portal Dashboard |
| **🛍️ Demo Customer** | `user@shoping.com` | `User@123` | Storefront + Shopping Cart + `/Account` Orders |

---

## 🌟 Key Features

### 🛍️ 1. Customer Storefront & Shopping Experience
- **Dynamic Catalog & Advanced Filtering**: Filter products by multiple categories, price ranges, search terms, and instant sorting (Price: Low to High, Price: High to Low, Newest Arrivals, Top Rated).
- **Product Details & Customer Reviews**: Rich product presentations with high-definition imagery, stock status badges, dynamic discount calculations, customer reviews, and interactive 5-star rating submissions.
- **Persistent Shopping Cart**: Session-backed shopping cart with dynamic item quantity updates, real-time subtotal calculation, instant removal, and clear-cart actions.
- **Secure Checkout Pipeline**: Enforced authenticated checkout workflow with customer contact verification, delivery address input, and multiple payment methods (Credit Card, PayPal, Cash on Delivery).
- **Order Tracking & Printable Receipts**: Live order lifecycle progression tracker (Confirmed -> Processing -> Dispatched -> Delivered) with a clean, print-ready receipt layout.
- **User Profile & Order History**: Comprehensive customer dashboard showing all historical orders with order status badges and detailed itemized invoices.

### 🛡️ 2. Admin Management Portal (/Admin)
- **Executive Analytics Dashboard**: Real-time KPI summaries including Total Sales Revenue, Total Orders, Product Count, and Customer Volume, alongside recent orders tracking.
- **Product Inventory Management (CRUD)**: Full inventory control with SKU tracking, category mapping, price & discount configuration, stock quantity updates, and image upload/preview.
- **Category Taxonomy Management (CRUD)**: Organize store taxonomy with custom Bootstrap Icons, descriptions, and featured flags.
- **Order Management Workflow**: Manage and transition order states (`Pending` ➔ `Processing` ➔ `Shipped` ➔ `Delivered` / `Cancelled`) and inspect full customer shipping records.
- **Customer Directory**: Audit registered customers, view contact information, registration timestamps, and assigned security roles.

### 🔒 3. Enterprise Security & Architecture
- **ASP.NET Core Identity**: Secure password hashing, multi-role authorization (Admin vs Customer), cookie-based authentication, and access-denied handling.
- **CSRF Protection**: Integrated Anti-Forgery validation across all postback operations.
- **Secure Data Access**: Parameterized queries via Entity Framework Core to eliminate SQL injection vulnerabilities.
- **Flexible Dual Database Provider**: Automatically supports **Microsoft SQL Server** for enterprise/local environments and **SQLite** for zero-configuration cloud deployments.
- **Automatic Zero-Configuration Startup**: The application auto-migrates and seeds initial categories, flagship tech products, customer reviews, and default accounts on the very first run.

---

## 🏗️ Architecture & Project Structure

```plaintext
Shoping/
├── Shoping.sln                          # Solution Root File
│
├── Shoping.DAL/                         # Data Access Layer
│   ├── Context/
│   │   └── AppDbContext.cs              # EF Core Database Context & Model Configurations
│   ├── Entities/                        # Domain Entity Models (Product, Category, Order, Cart, User, etc.)
│   ├── Repositories/                    # Generic Repository & Unit of Work implementation
│   └── Seeder/
│       └── DbInitializer.cs             # Automatic DB creation & initial seed data
│
├── Shoping.BLL/                         # Business Logic Layer
│   ├── DTOs/                            # Data Transfer Objects (Products, Orders, Auth, Categories, etc.)
│   ├── Interfaces/                      # Service Contracts (IProductService, IOrderService, etc.)
│   └── Services/                        # Business logic implementations
│
└── Shoping.Presentation/                # Presentation Layer (ASP.NET Core 9 MVC)
    ├── Areas/
    │   └── Admin/                       # Dedicated Administration Portal (Controllers & Views)
    ├── Controllers/                     # Storefront MVC Controllers (Home, Shop, Cart, Checkout, Account)
    ├── Views/                           # Razor Views with 2026 UI Design System
    ├── wwwroot/                         # Static Assets (Custom CSS, JS, Vendor Libraries)
    ├── appsettings.json                 # Connection Strings & App Configurations
    └── Program.cs                       # DI Container, Middleware Pipeline & Seeding
```

---

## 🚀 Quick Start Guide (Local Development)

### Prerequisites
- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) installed on your machine.
- [Microsoft SQL Server](https://www.microsoft.com/sql-server) or **LocalDB** (included with Visual Studio).

### 1. Clone the Repository
```bash
git clone https://github.com/LubnaSameh/Shopping-FullStack.git
cd Shopping-FullStack
```

### 2. Configure Database Connection (Optional)
By default, the application is configured with auto-seeding. You can adjust `Shoping.Presentation/appsettings.json` if using a custom SQL Server instance:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.;Database=ShopingDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
}
```

### 3. Run the Application
You can run the project directly from the CLI:
```bash
dotnet run --project Shoping.Presentation
```
Or open `Shoping.sln` in **Visual Studio 2022 / 2025** or **JetBrains Rider** and press **F5**.

> 💡 **Note**: On the initial run, the application will automatically create the database and seed it with demo categories, products, customer reviews, and admin/user accounts.

---

## 🎨 UI/UX Design System
- Modern **2026 Design Language** with soft glassmorphism, gradient accents, and micro-interactions.
- Fully responsive across mobile, tablet, and ultra-wide desktop screens.
- Interactive alerts and toasts with **SweetAlert2** and **Bootstrap Toasts**.
- Accessible semantic markup and modern typography using the **Inter** & **Plus Jakarta Sans** font stacks.

---

## 📄 License
This project is open-source and available under the [MIT License](LICENSE).
