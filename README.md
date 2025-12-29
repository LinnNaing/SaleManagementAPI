# Sale Management System API

A robust .NET Web API designed to manage sales transactions, generate performance reports, and handle user authentication. 

##  Business Scenario
The system is built to address the following business requirements:
* **Transaction Recording:** Reliable storage of granular sales data.
* **Performance Tracking:** View sales metrics by Region, Category, and Date.
* **Management Reporting:** Dynamic generation of aggregated reports.
* **Secure Access:** Authenticated access to sensitive financial data.

---

## 🛠 Tech Stack
* **Framework:** .NET (EF Core)
* **Type:** RESTful Web API
* **Database:** SQLite (Chosen for portability and ease of setup)
* **ORM:** Entity Framework Core
* **Caching:** IMemoryCache (In-Memory Caching)
* **Authentication:** JWT (JSON Web Tokens) / 
* **Documentation:** Swagger 

**Repository:**
You can test the backend repository here: [https://github.com/LinnNaing/SaleManagementAPI/]

---

## 🏗 Architecture Decisions
This project follows a **Layered Monolith** approach within a single API project structure, prioritizing simplicity and development speed while maintaining clear separation of concerns.

### 1. Project Structure
The solution is organized to group related concerns logically:
* **`Controllers/`**: Handles HTTP requests and response formatting (e.g., `ReportsController`, `SalesController`).
* **`Data/`**: Contains the `AppDbContext` and `DataSeeder` for database interactions and initial data population.
* **`Models/`**: Represents the database entities (e.g., `Sale`, `User`).
* **`DTOs/`**: (Data Transfer Objects) Used to decouple the internal database models from the external API response (e.g., `SalesSummaryDto`). This ensures that database schema changes do not immediately break API contracts.
* **`Migrations/`**: Version control for the database schema.

### 2. Performance & Caching
* **In-Memory Caching:** Implemented in `ReportsController` to cache expensive aggregation queries (like Sales Summaries). This reduces database load for frequently accessed dashboards.
* **Database Indexing:** SQLite is used with EF Core optimizations to ensure fast lookups on filtered columns like `SaleDate` and `Region`.

### 3. Direct DbContext Usage vs. Repository Pattern
* **Decision:** For this iteration, `AppDbContext` is injected directly into Controllers.
* **Reasoning:** Given the scope of the micro-service/API, the overhead of a full Repository/Unit of Work pattern was deemed unnecessary. EF Core already implements the Repository pattern and Unit of Work internally. This reduces boilerplate code while maintaining testability via In-Memory database providers.

---


### 1. SQLite vs. SQL Server
* **Choice:** SQLite.
* **Pros:** Zero-configuration, file-based, easy to share and demo (perfect for POCs).
* **Cons:** Not suitable for high-concurrency write operations in a large-scale distributed environment.
* **Mitigation:** The system uses EF Core, so switching to MSSQL 

### 2. In-Memory Caching vs. Distributed Caching (Redis)
* **Choice:** `IMemoryCache` (Local RAM).
* **Pros:** Extremely fast and simple to implement.

---

##  Setup Instructions

### Prerequisites
1.  Install the [.NET SDK](https://dotnet.microsoft.com/download) (Version 6.0 or later).
2.  Clone the repository to your local machine.

### Installation & Database Setup
1.  **Navigate to the project directory:**
    ```bash
    cd SaleDashboardApi
    ```

2.  **Restore dependencies:**
    ```bash
    dotnet restore
    ```

3.  **Apply Database Migrations:**
    This command creates the local SQLite database (`sales.db`) based on the current models.
    ```bash
    dotnet ef database update
    ```

    *Note: If you need to recreate the initial migration:*
    ```bash
    dotnet ef migrations add InitialCreate
    dotnet ef database update
    ```

4.  **Run the Application:**
    ```bash
    dotnet run
    ```
    The API will typically launch at `http://localhost:5000` or `https://localhost:7001` (check your `launchSettings.json`).

---

##  Database Schema

### 1. Sales Table
*To store sales transactions and use for reporting & exports.*

| Column | Type | Description |
| :--- | :--- | :--- |
| `Id` | `int (PK)` | Unique Identifier |
| `SaleDate` | `DateTime` | Date of transaction |
| `Product` | `string` | Name of the item |
| `Category` | `string` | Product grouping |
| `Amount` | `decimal` | Transaction value |
| `Region` | `string` | Geographical location |

