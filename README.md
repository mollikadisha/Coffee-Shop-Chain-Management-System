# ☕ Coffee Shop Chain Management System

A Windows desktop application for managing a multi-branch coffee shop chain ("Bean & Brew"), built with **C#**, **Windows Forms (.NET 8)** and **SQL Server**. It has separate dashboards for the Super Admin, Branch Admins and Customers.

## ✨ Features

### Super Admin
- Approve, suspend, reject or delete shop branches and their owners
- View all platform users with search and filters
- Track sales across branches with a 10% platform commission
- Find low-rated branches (default: average rating below 2.5)
- Moderate customer reviews and rename menu categories

### Branch Admin (Shop Owner)
- Add, update, delete and search menu items
- Low-stock alerts and quick restocking
- Branch earnings report
- Create and remove discount offers
- Read customer reviews and manage the branch and owner profile

### Customer
- Search and filter products by category, branch, price range and availability/offers
- View product details, rate and review items
- Cart with active discounts applied automatically
- Checkout with Cash, bKash, Nagad or Card (recorded only, no real payment gateway)
- Order history with printable and savable (`.txt`) invoices
- Profile and password management

## 🛠️ Tech Stack

| Layer | Technology |
|---|---|
| Language | C# |
| UI | Windows Forms |
| Framework | .NET 8 (`net8.0-windows`) |
| Database | Microsoft SQL Server (Express) |
| Data access | ADO.NET (`Microsoft.Data.SqlClient` 5.2.2) |

## 📁 Project Structure

```
├── CoffeeShopChain.sln
├── database/
│   └── schema.sql          # Tables, sample data and example queries
├── docs/
│   ├── diagrams/           # ER diagram (PNG and DBML)
│   └── screenshots/
└── src/CoffeeShopChain/
    ├── Data/               # Database helper and login session
    ├── Forms/              # All application screens
    ├── Models/             # User, Shop, Product, Order, etc.
    ├── UI/                 # Theme and invoice helpers
    ├── App.config          # Connection string
    └── Program.cs          # Entry point
```

## 🗄️ Database Design

Eight tables: `Users`, `Shops`, `Products`, `Cart`, `Orders`, `OrderItems`, `Reviews` and `Offers`.

![Database Schema](docs/diagrams/sql-schema-diagram.png)

## 🚀 Getting Started

### Prerequisites
- Windows 10 or 11
- Visual Studio 2022 with the **.NET desktop development** workload
- .NET 8 SDK
- SQL Server Express and SQL Server Management Studio (SSMS)

### Setup

1. **Clone the repository**
   ```bash
   git clone https://github.com/mollikadisha/Coffee-Shop-Chain-Management-System.git
   cd Coffee-Shop-Chain-Management-System
   ```

2. **Create the database.** Open `database/schema.sql` in SSMS and execute it.

   > ⚠️ The script **drops and recreates** `CoffeeShopChainDB` if it already exists.

3. **Check the connection string** in `src/CoffeeShopChain/App.config`. The default uses `.\SQLEXPRESS` with Windows Authentication; change `Server=` if your instance name differs.

4. **Run the app.** Open `CoffeeShopChain.sln` in Visual Studio and press **F5**, or run:
   ```bash
   dotnet run --project src/CoffeeShopChain
   ```

## 🔑 Demo Accounts

All sample accounts use the password `123456`.

| Role | Email |
|---|---|
| Super Admin | `superadmin@coffee.com` |
| Branch Admin (Uttara) | `uttara@coffee.com` |
| Branch Admin (Banani) | `banani@coffee.com` |
| Branch Admin (Dhanmondi) | `dhanmondi@coffee.com` |
| Customer | `customer1@coffee.com` |

`gulshan@coffee.com` is pending approval and `mirpur@coffee.com` is suspended, so you can try the approval and suspension flows.

## 📸 Screenshots

### Authentication
| Login | Sign Up |
|:---:|:---:|
| ![Login](docs/screenshots/01-login.png) | ![Sign Up](docs/screenshots/02-signup.png) |

### Super Admin
| Dashboard | Manage Shops |
|:---:|:---:|
| ![Dashboard](docs/screenshots/03-superadmin-dashboard.png) | ![Manage Shops](docs/screenshots/04-superadmin-manage-shops.png) |
| **Sales & Commission** | **Low-Rated Shops** |
| ![Sales & Commission](docs/screenshots/05-superadmin-sales-commission.png) | ![Low-Rated Shops](docs/screenshots/06-superadmin-low-rated-shops.png) |
| **User Directory** | **Review Moderation** |
| ![User Directory](docs/screenshots/16-superadmin-users.png) | ![Review Moderation](docs/screenshots/17-superadmin-reviews.png) |
| **Categories** |  |
| ![Categories](docs/screenshots/18-superadmin-categories.png) |  |

### Branch Admin
| Dashboard | Menu Management |
|:---:|:---:|
| ![Dashboard](docs/screenshots/07-admin-dashboard.png) | ![Menu Management](docs/screenshots/08-admin-product-crud.png) |
| **Inventory & Low Stock** | **Earnings Report** |
| ![Inventory & Low Stock](docs/screenshots/09-admin-inventory-low-stock.png) | ![Earnings Report](docs/screenshots/10-admin-earnings-report.png) |
| **Discount Offers** | **Customer Reviews** |
| ![Discount Offers](docs/screenshots/19-admin-offers.png) | ![Customer Reviews](docs/screenshots/20-admin-reviews.png) |
| **Profile & Password** |  |
| ![Profile & Password](docs/screenshots/21-admin-profile.png) |  |

### Customer
| Browse & Filter | Product Details & Reviews |
|:---:|:---:|
| ![Browse & Filter](docs/screenshots/11-customer-browse-filters.png) | ![Product Details & Reviews](docs/screenshots/12-customer-product-details-reviews.png) |
| **Cart** | **Checkout & Invoice** |
| ![Cart](docs/screenshots/13-customer-cart.png) | ![Checkout & Invoice](docs/screenshots/14-customer-checkout-invoice.png) |
| **Order History** | **Profile** |
| ![Order History](docs/screenshots/15-customer-order-history.png) | ![Profile](docs/screenshots/22-customer-profile.png) |

## ⚠️ Limitations

This is an academic/learning project. Passwords are stored in plain text, so do not use real credentials. Password hashing would be needed before any real-world use.

## 👤 Author

[BishwojitSarkar](https://github.com/BishwojitSarkar)
[MollikaChowdhury](https://github.com/mollikadisha)
[MehediHasanPolash](https://github.com/mehedihasanpolashpp03)
[KhandakerAzizulHakim](https://github.com/Azizul-hype)
