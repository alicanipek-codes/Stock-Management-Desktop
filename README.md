# 🗃️ Stock-Management-Desktop

A desktop application built with .NET Framework WinForms and ADO.NET, designed for small, medium, and large-scale businesses to manage stock, orders, and products efficiently.

---

## 🚀 Features

- 📦 **Stock Management** — Add, update, delete and track stock levels
- 📋 **Order Processing** — Create and manage customer orders
- 🏷️ **Product Listing** — Full product catalog management
- 📊 **Reporting** — Stock and order reports
- 🔐 User login & role management
- 🗄️ Fully stored-procedure-driven database layer
- ⚡ Dynamic data management — zero hard-coded values

---

## 🏗️ Architecture

```
├── Presentation Layer   → .NET Framework WinForms (UI)
├── Business Layer       → Business logic & validation
└── Data Access Layer    → ADO.NET + MSSQL Stored Procedures
```

---

## 🛠️ Tech Stack

| Layer | Technology |
|-------|-----------|
| Desktop UI | .NET Framework, WinForms |
| Backend | C# |
| Database | MSSQL, T-SQL |
| Data Access | ADO.NET |
| DB Objects | Stored Procedures, Functions, Triggers, Views, Constraints |

---

## 📦 Getting Started

### Prerequisites

- [.NET Framework 4.8](https://dotnet.microsoft.com/download/dotnet-framework)
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads)
- [Visual Studio 2022](https://visualstudio.microsoft.com/)

### Installation

1. Clone the repository
```bash
git clone https://github.com/alicanipek-codes/Stock-Management-Desktop.git
cd Stock-Management-Desktop
```

2. Update the connection string in `App.config`
```xml
<connectionStrings>
  <add name="DefaultConnection" 
       connectionString="Server=YOUR_SERVER;Database=StockDb;Trusted_Connection=True;" 
       providerName="System.Data.SqlClient"/>
</connectionStrings>
```

3. Execute the SQL scripts in `/Database` folder to create tables and stored procedures

4. Build and run the solution in Visual Studio

---

## 📸 Screenshots

> _Screenshots coming soon_

---

## 👤 Author

**Alican İPEK**  
Full Stack Developer | .NET Core | Backend Developer  
📧 ipekalican03@gmail.com  
🔗 [GitHub](https://github.com/alicanipek-codes)  
📍 Karşıyaka, İzmir, Türkiye

---

## 📄 License

This project is for portfolio purposes.
