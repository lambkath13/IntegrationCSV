# IntegrationApp

## 📌 Task
This project solves the following task:

- Import a **CSV file** (from an external system).  
- Store data in **SQL Server** in a single table `Employees`.  
- Display imported employees in a **grid** (with sorting, searching, editing).  
- Show the number of successfully imported rows.  
- Provide **unit tests**.  
- Treat the app as a **real-world product**: commented, tested, clean.

---

## 🚀 Technologies
- **.NET 8** (ASP.NET Core MVC)  
- **Entity Framework Core (SQL Server)**  
- **CsvHelper** – parsing CSV files  
- **DataTables** – grid with paging, search, sorting  
- **xUnit + Moq** – unit testing  

---

## 📂 Project Structure
IntegrationApp.sln
IntegrationApp/ → Main MVC application
├── Controllers/ → EmployeeController
├── Data/ → EF Core DbContext + migrations
├── Models/ → Employee entity
├── Service/ → EmployeeService (business logic)
├── Views/ → Razor views (Index, Edit)
└── IntegrationApp.csproj
IntegrationApp.Tests/ → Unit & integration tests
├── EmployeeControllerTests.cs
├── EmployeeServiceTests.cs
├── EmployeeIntegrationTests.cs
└── IntegrationApp.Tests.csproj
dataset.csv → Example CSV file
README.md → Project documentation

Database
Apply EF Core migrations and create the database:
```bash
dotnet ef database update --project IntegrationApp
```
3. Run the application
dotnet run --project IntegrationApp

The app will be available at:
👉 https://localhost:5001/Employee

4. Run tests
```bash
dotnet test
```

The CSV file must contain the following headers:

Personnel_Records.Payroll_Number,
Personnel_Records.Forenames,
Personnel_Records.Surname,
Personnel_Records.Date_of_Birth,
Personnel_Records.Telephone,
Personnel_Records.Mobile,
Personnel_Records.Address,
Personnel_Records.Address_2,
Personnel_Records.Postcode,
Personnel_Records.EMail_Home,
Personnel_Records.Start_Date

📋 Features:
📥 Import employees from CSV
📊 Grid with sorting, paging, searching (via DataTables)
✏️ Edit employee data
✅ Unit tests for Service and Controller
🧪 Integration test with InMemory DB

✅ Usage
Open the Employee Management page at https://localhost:5001/Employee
Upload a valid dataset.csv and click Import.
The imported employees will be stored in the DB and displayed in the grid.
You can search, sort, and edit employee records directly on the page.
