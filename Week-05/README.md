# EmployeeManagement.API — Week 05 (ASP.NET Core Identity, JWT & RBAC)

A complete RESTful Web API built with **ASP.NET Core** and **Entity Framework Core**, secured using **ASP.NET Core Identity**, **JWT Bearer Authentication**, and **Role-Based Access Control (RBAC)**.

This guide walks you step-by-step through setting up the project, running the database migrations, authenticating via Swagger UI, and testing every endpoint and HTTP status code with real-world examples.

## Table of Contents

1. [Features Implemented](#features-implemented)
2. [Tech Stack](#tech-stack)
3. [Project Structure](#project-structure)
4. [Security Cleanup Before Pushing to GitHub](#security-cleanup-before-pushing-to-github)
5. [Prerequisites](#prerequisites)
6. [Getting Started (Step-by-Step)](#getting-started-step-by-step)
7. [Default Seeded Accounts & Roles](#default-seeded-accounts--roles)
8. [API Endpoints Overview](#api-endpoints-overview)
9. [Complete Walkthrough & Real Examples (Swagger)](#complete-walkthrough--real-examples-swagger)
   - [Case 1: Access Denied Without Token (`401 Unauthorized`)](#case-1-access-denied-without-token-401-unauthorized)
   - [Case 2: Admin Login & Obtaining JWT (`200 OK`)](#case-2-admin-login--obtaining-jwt-200-ok)
   - [Case 3: Authorizing Swagger UI & Fetching Employees (`200 OK`)](#case-3-authorizing-swagger-ui--fetching-employees-200-ok)
   - [Case 4: Fetching a Non-Existent Employee (`404 Not Found`)](#case-4-fetching-a-non-existent-employee-404-not-found)
   - [Case 5: Creating an Employee with Invalid Foreign Key (`400 Bad Request`)](#case-5-creating-an-employee-with-invalid-foreign-key-400-bad-request)
   - [Case 6: Creating a Valid Employee as Admin (`201 Created`)](#case-6-creating-a-valid-employee-as-admin-201-created)
   - [Case 7: Role-Based Restriction for Regular Users (`403 Forbidden`)](#case-7-role-based-restriction-for-regular-users-403-forbidden)

## Features Implemented

- **ASP.NET Core Identity Integration:** Extended `EmDbContext` using `IdentityDbContext<IdentityUser>` to manage users, roles, and claims in SQL Server.
- **JWT Bearer Authentication:** Stateless token generation on login/register with validation for `Issuer`, `Audience`, `Lifetime`, and `SigningKey`.
- **Automatic Database Seeding:** Automatically creates `Admin` and `Employee` roles along with a default `Admin` account on startup (`IdentitySeed`).
- **Role-Based Access Control (RBAC):**
  - Any authenticated user (`Admin` or `Employee`) can read employee records (`GET`).
  - Only users with the `Admin` role can create, update, or delete employee records (`POST`, `PUT`, `DELETE`).
- **Swagger Bearer Support:** Configured OpenAPI security definitions so developers can test protected endpoints directly from Swagger UI.

## Tech Stack

- **.NET / ASP.NET Core Web API**
- **Entity Framework Core & SQL Server**
- **ASP.NET Core Identity** (`Microsoft.AspNetCore.Identity.EntityFrameworkCore`)
- **JWT Bearer Authentication** (`Microsoft.AspNetCore.Authentication.JwtBearer`)
- **Swashbuckle / Swagger UI**

## Project Structure

> **Update Note:** The folder structure below has been corrected to reflect the actual layout inside `EmployeeManagement.API`, including `Models/DTOs/` and `Migrations/`.

```text
EmployeeManagement.API/
├── Controllers/
│   ├── AuthController.cs              # Register & Login endpoints returning JWT tokens
│   └── EmployeesController.cs         # Protected CRUD endpoints with [Authorize] & RBAC
├── Data/
│   ├── EmDbContext.cs                 # Inherits from IdentityDbContext<IdentityUser>
│   └── IdentitySeed.cs                # Seeds Admin/Employee roles and default Admin user
├── Migrations/                        # EF Core migrations (Domain + Identity tables)
├── Models/
│   ├── Domain/
│   │   ├── Department.cs
│   │   ├── Employee.cs
│   │   └── JobPosition.cs
│   └── DTOs/
│       ├── AuthDtos.cs                # RegisterDto, LoginDto, AuthResponseDto
│       └── EmployeeDtos.cs            # EmployeeDto, EmployeeCreateDto
├── Properties/
│   └── launchSettings.json
├── appsettings.json                   # Safe template (no production secrets)
├── appsettings.Development.json       # Local overrides (ignored / sanitized before push)
├── EmployeeManagement.API.csproj
└── Program.cs                         # DI container, Identity, JWT, Seeding & Swagger setup
```

## Security Cleanup Before Pushing to GitHub

Before committing and pushing Week 05 to GitHub, remove or exclude sensitive files and hardcoded secrets so they are never leaked into version control:

1. **Remove / Exclude Local Build & Environment Artifacts (via `.gitignore`):**
   - `bin/` and `obj/` folders
   - `.vs/` and IDE user settings (`.user`, `.suo`)
   - Local SQLite/database files (`*.mdf`, `*.ldf`, `*.db`) if present inside the project folder
2. **Sanitize Secrets & Connection Strings:**
   - Never commit real production connection strings (SQL Server credentials/passwords) in `appsettings.json` or `appsettings.Development.json`.
   - Never commit real/production `Jwt:Key` signing secrets. Use **User Secrets** (`dotnet user-secrets`) locally or environment variables in deployment.
3. **Review Seeded Demo Credentials:**
   - The `Admin` seed credentials (`admin@employeemanagement.local` / `Admin@12345`) are strictly for local development/testing. In any staging or production environment, disable automatic seeding or load credentials from secure environment variables.
4. **Check Git History (If Already Committed):**
   - If a secret or `appsettings.Development.json` with real credentials was already committed, rotate the key/password immediately and remove it from Git history before making the repository public.

## Prerequisites

Before running the project, make sure you have:

1. **.NET SDK** (NET 8 / 9 / 10+ installed)
2. **SQL Server** (LocalDB, Express, or Developer Edition)
3. **EF Core CLI Tool** (install globally if not installed):

   ```bash
   dotnet tool install --global dotnet-ef
   ```

## Getting Started (Step-by-Step)

### 1. Clone the Repository

```bash
git clone https://github.com/Abdalrhmanalzokimi/FullStack-Internship.git
cd FullStack-Internship/Week-05/EmployeeManagement.API
```

### 2. Configure `appsettings.json`

Verify that your SQL Server connection string and JWT settings are properly configured in `appsettings.json` (or via `dotnet user-secrets`):

```json
{
  "ConnectionStrings": {
    "EmployeeManagementConnectionString": "Server=.;Database=EmployeeManagementDb;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "Jwt": {
    "Key": "DevOnly_ReplaceWithLongSecretKey_AtLeast32Chars!",
    "Issuer": "EmployeeManagement.API",
    "Audience": "EmployeeManagement.Client"
  }
}
```

### 3. Apply Database Migrations

Run the following command inside the `EmployeeManagement.API` folder to create the database and Identity tables:

```bash
dotnet ef database update
```

### 4. Run the Application

```bash
dotnet run
```

Once running, open your browser and navigate to Swagger UI (typically `https://localhost:<port>/swagger`).

## Default Seeded Accounts & Roles

When the application starts for the first time, `IdentitySeed` automatically creates:

- **Roles:** `Admin`, `Employee`
- **Default Admin Account:**
  - **Email:** `admin@employeemanagement.local`
  - **Password:** `Admin@12345`

## API Endpoints Overview

### Authentication (`/api/Auth`)

| Method | Endpoint | Access | Description |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/Auth/register` | Public | Registers a new user and assigns the `Employee` role |
| `POST` | `/api/Auth/login` | Public | Authenticates credentials and returns a JWT token |

### Employees (`/api/Employees`)

| Method | Endpoint | Access | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/Employees` | Authenticated (`Admin`, `Employee`) | Retrieves all employees with department & job details |
| `GET` | `/api/Employees/{id}` | Authenticated (`Admin`, `Employee`) | Retrieves a specific employee by ID |
| `POST` | `/api/Employees` | `Admin` Only | Creates a new employee record |
| `PUT` | `/api/Employees/{id}` | `Admin` Only | Updates an existing employee record |
| `DELETE` | `/api/Employees/{id}` | `Admin` Only | Deletes an employee record |

## Complete Walkthrough & Real Examples (Swagger)

Follow these 7 steps in order inside Swagger UI to test every authentication, authorization, and validation scenario.

### Case 1: Access Denied Without Token (`401 Unauthorized`)

**Goal:** Verify that unauthenticated requests cannot access protected employee data.

1. Ensure you are **not** logged in via the Swagger **Authorize** button.
2. Expand **`GET /api/Employees`** → click **Try it out** → click **Execute**.

**Expected Response (`401 Unauthorized`):**

- **Status Code:** `401`
- **Response Headers:** `www-authenticate: Bearer`

### Case 2: Admin Login & Obtaining JWT (`200 OK`)

**Goal:** Authenticate using the seeded `Admin` account to receive a signed JWT token.

1. Expand **`POST /api/Auth/login`** → click **Try it out**.
2. Paste the following **Request Body** and click **Execute**:

   ```json
   {
     "email": "admin@employeemanagement.local",
     "password": "Admin@12345"
   }
   ```

**Expected Response (`200 OK`):**

```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "email": "admin@employeemanagement.local",
  "roles": [
    "Admin"
  ]
}
```

3. Copy the value of `"token"` (without quotation marks).

### Case 3: Authorizing Swagger UI & Fetching Employees (`200 OK`)

**Goal:** Attach the JWT token to Swagger requests and retrieve the employee list.

1. Click the **Authorize** button at the top right of Swagger UI.
2. Paste the copied JWT token into the **Value** field (without the `Bearer ` prefix) → click **Authorize** → click **Close**.
3. Expand **`GET /api/Employees`** → click **Try it out** → click **Execute**.

**Expected Response (`200 OK`):**

```json
[
  {
    "id": 1,
    "fullName": "Tariq Mansour",
    "email": "tariq.m.updated@company.com",
    "departmentId": 1,
    "departmentName": "Information Technology",
    "jobPositionId": 1,
    "jobPositionTitle": "Software Engineer"
  },
  {
    "id": 2,
    "fullName": "Lina Haddad",
    "email": "lina.haddad@company.com",
    "departmentId": 1,
    "departmentName": "Information Technology",
    "jobPositionId": 2,
    "jobPositionTitle": "Backend Developer"
  }
]
```

### Case 4: Fetching a Non-Existent Employee (`404 Not Found`)

**Goal:** Verify proper `404` handling when requesting an ID that does not exist.

1. Keep the `Admin` token active.
2. Expand **`GET /api/Employees/{id}`** → click **Try it out**.
3. Enter `99999` in the `id` field → click **Execute**.

**Expected Response (`404 Not Found`):**

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.5",
  "title": "Not Found",
  "status": 404
}
```

### Case 5: Creating an Employee with Invalid Foreign Key (`400 Bad Request`)

**Goal:** Verify input validation when referencing a non-existent `departmentId` or `jobPositionId`.

1. Expand **`POST /api/Employees`** → click **Try it out**.
2. Paste the following **Request Body** (using invalid `departmentId: 9999`) → click **Execute**:

   ```json
   {
     "fullName": "Bad Dept User",
     "email": "bad.dept@company.local",
     "departmentId": 9999,
     "jobPositionId": 1
   }
   ```

**Expected Response (`400 Bad Request`):**

```text
DepartmentId or JobPositionId is not valid.
```

### Case 6: Creating a Valid Employee as Admin (`201 Created`)

**Goal:** Confirm that an authenticated `Admin` can create a new employee with valid foreign keys.

1. Expand **`POST /api/Employees`** → click **Try it out**.
2. Paste the following **Request Body** → click **Execute**:

   ```json
   {
     "fullName": "Nour Al-Ahmad",
     "email": "nour.ahmad@company.local",
     "departmentId": 1,
     "jobPositionId": 1
   }
   ```

**Expected Response (`201 Created`):**

```json
{
  "id": 4,
  "fullName": "Nour Al-Ahmad",
  "email": "nour.ahmad@company.local",
  "departmentId": 1,
  "departmentName": "Information Technology",
  "jobPositionId": 1,
  "jobPositionTitle": "Software Engineer"
}
```

### Case 7: Role-Based Restriction for Regular Users (`403 Forbidden`)

**Goal:** Verify that a standard `Employee` user can read data (`200 OK`) but is blocked from creating, updating, or deleting employees (`403 Forbidden`).

1. **Register a new standard user** via **`POST /api/Auth/register`**:

   ```json
   {
     "email": "emp1@company.local",
     "password": "User@12345"
   }
   ```

2. **Login as the new Employee** via **`POST /api/Auth/login`** using the same credentials and copy the new JWT token.
3. Click **Authorize** at the top of Swagger → click **Logout** → paste the `Employee` token → click **Authorize** → click **Close**.
4. Attempt to create an employee via **`POST /api/Employees`** (or delete via **`DELETE /api/Employees/{id}`**):

   ```json
   {
     "fullName": "Unauthorized Insert",
     "email": "test@company.local",
     "departmentId": 1,
     "jobPositionId": 1
   }
   ```

**Expected Response (`403 Forbidden`):**

- **Status Code:** `403` (Access denied because the user lacks the `Admin` role).