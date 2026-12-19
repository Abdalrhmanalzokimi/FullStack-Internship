# Employee Management System – Web API (Week 04)

A clean, beginner-friendly RESTful Web API built with **ASP.NET Core (.NET 10)**, **Entity Framework Core**, and **SQL Server**. This project manages **Departments**, **Job Positions**, and **Employees** with full Create, Read, Update, and Delete (CRUD) capabilities and an interactive **Swagger** web interface for easy testing without writing any code.

---

## What Does This Project Do?

Think of this system as the digital backend engine for a company's Human Resources (HR) system:
* **Departments:** Create, view, update, and remove company departments (e.g., *IT*, *HR*, *Finance*).
* **Job Positions:** Manage available job titles across the company (e.g., *Software Developer*, *Accountant*).
* **Employees:** Add new employees, view their full details (including their department name and job title), update their records, or remove them.
* **Data Protection & Validation:** Automatically prevents saving invalid emails, empty names, or linking an employee to a department or job position that does not exist.

---

## Database Structure

The API connects to a SQL Server database named **`EmployeeManagement`** consisting of three related tables:
1. **`Departments`** (`Id`, `Name`)
2. **`JobPositions`** (`Id`, `Title`)
3. **`Employees`** (`Id`, `FullName`, `Email`, `DepartmentId`, `JobPositionId`)

---

## Prerequisites (What You Need Before Running)

Before running the project on your Windows computer, make sure you have:
1. **[.NET 10 SDK](https://dotnet.microsoft.com/en-us/download)** installed.
2. **[Visual Studio 2022 / 2026](https://visualstudio.microsoft.com/)** (with the *ASP.NET and web development* workload).
3. **[SQL Server Express / Developer](https://www.microsoft.com/en-us/sql-server/sql-server-downloads)** and **[SQL Server Management Studio (SSMS)](https://learn.microsoft.com/en-us/ssms/install/install)**.

---

## Step-by-Step Setup & How to Run (No Coding Required)

### Step 1: Prepare the Database
1. Open **SQL Server Management Studio (SSMS)** and connect to your local SQL Server instance (for example: `YOUR-PC-NAME\SQLEXPRESS`).
2. Ensure the **`EmployeeManagement`** database (from Week 03) is created and contains the `Departments`, `JobPositions`, and `Employees` tables.

### Step 2: Configure Your Local Connection String
1. Open the solution file **`EmployeeManagement.API.sln`** in Visual Studio.
2. In the **Solution Explorer** panel on the right, open **`appsettings.json`**.
3. Update `Server=...` in `EmployeeManagementConnectionString` to match your own SQL Server name:
   ```json
   "ConnectionStrings": {
     "EmployeeManagementConnectionString": "Server=YOUR-SERVER-NAME\\SQLEXPRESS;Database=EmployeeManagement;Trusted_Connection=True;TrustServerCertificate=True;"
   }
   ```
   *(Note: Never put real passwords in `appsettings.json` if you plan to push your code to GitHub.)*

### Step 3: Run the Application
1. At the top toolbar in Visual Studio, make sure the run profile is set to **`https`** (or **`http`**).
2. Press **`F5`** (or click the green **Start** button).
3. Your web browser will automatically open the **Swagger UI** page at:
   * `https://localhost:7033/swagger` (or `http://localhost:5008/swagger`)

---

## How to Test the API Using Swagger

Swagger provides a visual webpage where you can test every feature with a few clicks:

1. **Create a Department First:**
   * Click **`POST /api/Departments`** → **Try it out**.
   * Enter `{"name": "IT"}` and click **Execute**. Note the returned `id` (e.g., `1`).
2. **Create a Job Position Second:**
   * Click **`POST /api/JobPositions`** → **Try it out**.
   * Enter `{"title": "Backend Developer"}` and click **Execute**. Note the returned `id` (e.g., `1`).
3. **Add an Employee:**
   * Click **`POST /api/Employees`** → **Try it out**.
   * Enter:
     ```json
     {
       "fullName": "Ahmad Ali",
       "email": "ahmad@company.com",
       "departmentId": 1,
       "jobPositionId": 1
     }
     ```
   * Click **Execute** to save the employee directly into SQL Server.
4. **View, Update, or Delete:**
   * Use **`GET`** to list all records or find one by `id`.
   * Use **`PUT`** to edit an existing record.
   * Use **`DELETE`** to remove a record.

---

## API Endpoints Overview

| Entity | Method | Endpoint | Description |
| :--- | :--- | :--- | :--- |
| **Departments** | `GET` | `/api/Departments` | Get all departments |
| **Departments** | `GET` | `/api/Departments/{id}` | Get a specific department by ID |
| **Departments** | `POST` | `/api/Departments` | Create a new department |
| **Departments** | `PUT` | `/api/Departments/{id}` | Update an existing department |
| **Departments** | `DELETE` | `/api/Departments/{id}` | Delete a department |
| **JobPositions** | `GET` | `/api/JobPositions` | Get all job positions |
| **JobPositions** | `GET` | `/api/JobPositions/{id}` | Get a specific job position by ID |
| **JobPositions** | `POST` | `/api/JobPositions` | Create a new job position |
| **JobPositions** | `PUT` | `/api/JobPositions/{id}` | Update an existing job position |
| **JobPositions** | `DELETE` | `/api/JobPositions/{id}` | Delete a job position |
| **Employees** | `GET` | `/api/Employees` | Get all employees with department & job title |
| **Employees** | `GET` | `/api/Employees/{id}` | Get a specific employee by ID |
| **Employees** | `POST` | `/api/Employees` | Add a new employee (validates foreign keys) |
| **Employees** | `PUT` | `/api/Employees/{id}` | Update an existing employee |
| **Employees** | `DELETE` | `/api/Employees/{id}` | Delete an employee |

---

## Project Structure

```text
Week-04/
└── EmployeeManagement.API/
    ├── Controllers/        # API endpoints (Departments, JobPositions, Employees)
    ├── Data/               # EmDbContext (EF Core database configuration)
    ├── Models/
    │   ├── Domain/         # Database table entities
    │   └── DTOs/           # Data Transfer Objects & input validation rules
    ├── Properties/         # launchSettings.json (Swagger startup config)
    ├── appsettings.json    # Database connection string
    └── Program.cs          # App setup, Dependency Injection, and Swagger middleware
```