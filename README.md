# Personal Budgeting and Expense Tracking System

A C# Windows Forms desktop application integrated with Microsoft SQL Server that allows users to record financial transactions, categorize expenses, set monthly budget goals, and visualize monthly cash flow.

## Features

* **User Authentication:** Secure login screen validating credentials against SQL Server using SHA-256 password hashing.
* **Current Month Dashboard:** Displays current monthly income, expenses, budget goal, net balance, and a visual bar chart comparing income vs. expenses.
* **Transaction Management (CRUD):** Add, edit, delete, and view income and expense records with real-time input validation (`ErrorProvider`) and required field highlighting.
* **Budget Management:** Set or update monthly budget goals and track historical performance (Budgeted vs. Actual Spent and Variance).
* **Zero-Config Database Initialization:** Automatically detects the local SQL Server instance (`(localdb)\MSSQLLocalDB`, `.\SQLEXPRESS`, or `localhost`) and generates the `BudgetTrackerDB` database, tables, and default user on first launch.

---

## Architecture & OOP Design

The project follows a layered architecture to separate UI, business models, and database access:

* **`/Models` (Inheritance & Polymorphism):**
  * `Transaction` (Abstract base class)
  * `IncomeTransaction` & `ExpenseTransaction` (Derived classes overriding `GetSignedAmount()` and `Type`)
  * `Budget` (Encapsulates monthly goals and computed variance)
* **`/Data` (Interfaces & Data Access):**
  * `IRepository<T>` (Generic CRUD interface)
  * `TransactionRepository`, `BudgetRepository`, and `UserRepository` (Parameterized ADO.NET SQL queries)
  * `DatabaseHelper` (Auto-connection resolver, schema initializer, and SHA-256 hashing utility)
* **`/Forms` (Multi-Form UI & Validation):**
  * `LoginForm`, `DashboardForm`, `TransactionForm`, and `BudgetForm`

---

## Getting Started

### Prerequisites
* Windows OS with **Visual Studio 2019 or 2022** (.NET Desktop Development workload)
* **Microsoft SQL Server** (LocalDB, SQL Server Express, or SQL Server Developer Edition)

### Installation & Running
1. Clone this repository:
   ```bash
   git clone https://github.com
   ```
2. Open the `.sln` solution file in **Visual Studio**.
3. Press **F5** (or click **Start**) to build and run the application.
   * *Note:* On first run, the application automatically creates `BudgetTrackerDB` and seeds the default account. (A manual schema script is also available in `/Database/schema.sql` if needed).

### Default Login Credentials
* **Username:** `admin`
* **Password:** `password123`

this was a solo effort 
