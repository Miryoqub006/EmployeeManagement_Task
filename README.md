# Employee Management System (.NET 8)

A professional employee data management application that allows users to import, store, and manage employee records from CSV files with advanced features like automated sorting and unit testing.

## 🚀 Key Features

* **Robust CSV Import:** Seamlessly imports employee data, handling multiple date formats (e.g., `dd/MM/yyyy`, `d/M/yyyy`) using **CsvHelper**.
* **Professional Mapping:** Implements `ClassMap` for clean separation between CSV structure and Database entities.
* **Automated Sorting:** Efficiently displays employees sorted by **Surname** (Ascending) directly from the SQL database.
* **Data Consistency:** Built with **Entity Framework Core** and SQL Server for reliable data persistence.
* **Unit Tested:** Core business logic is verified using **xUnit** and **Moq**, ensuring high code quality.

## 🛠 Tech Stack

* **Framework:** .NET 8 / ASP.NET Core MVC
* **ORM:** Entity Framework Core
* **Database:** SQL Server
* **Testing:** xUnit, Moq, FluentAssertions
* **UI:** Bootstrap 5, DataTables.net

## 📂 Project Structure

* `EmployeeManagementSystem`: Main web application (MVC).
* `EmployeeManagementSystem.Tests`: Unit test project for business logic validation.

## ⚙️ How to Run

1.  **Clone the repository:**
    ```bash
    git clone [https://github.com/Miryoqub006/EmployeeManagement_Task.git](https://github.com/Miryoqub006/EmployeeManagement_Task.git)
    ```
2.  **Update Connection String:** Check `appsettings.json` and update the `DefaultConnection` to match your local SQL Server instance.
3.  **Run Migrations:**
    ```bash
    Update-Database
    ```
4.  **Launch:** Press `F5` in Visual Studio.

## ✅ Implementation Notes
The project follows **Clean Code** principles and the **SOLID** design pattern. The import logic is decoupled from the controller through a dedicated service layer to ensure maintainability and testability.
