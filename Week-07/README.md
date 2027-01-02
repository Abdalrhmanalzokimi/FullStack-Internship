# internship-hr-ui — Week 07 (Angular CRUD & .NET API Integration)

A responsive frontend integration built with **Angular (Standalone Components & SSR)** for the HR Portal, connected to `EmployeeManagement.API` (ASP.NET Core + JWT) on `http://localhost:5008` while serving the UI on `http://localhost:4200`.

This guide walks you step-by-step through starting the backend API, configuring and running the Angular SSR server on port `4200`, reviewing the project structure, and verifying all CRUD flows with reload persistence (`F5`).

## Table of Contents

1. [Features Implemented](#features-implemented)
2. [Tech Stack](#tech-stack)
3. [Project Structure](#project-structure)
4. [Cleanup Before Pushing to GitHub](#cleanup-before-pushing-to-github)
5. [Prerequisites](#prerequisites)
6. [Getting Started (Step-by-Step)](#getting-started-step-by-step)
7. [Application Routes Overview](#application-routes-overview)
8. [Complete Walkthrough & Real Examples](#complete-walkthrough--real-examples)
   - [Case 1: Authenticated Login Flow & Session Storage (`/login`)](#case-1-authenticated-login-flow--session-storage-login)
   - [Case 2: Viewing & Searching Employees (`GET` + `200 OK`)](#case-2-viewing--searching-employees-get--200-ok)
   - [Case 3: Adding an Employee & Verifying Persistence (`POST` + `F5`)](#case-3-adding-an-employee--verifying-persistence-post--f5)
   - [Case 4: Updating an Employee & Verifying Persistence (`PUT` + `F5`)](#case-4-updating-an-employee--verifying-persistence-put--f5)
   - [Case 5: Deleting an Employee & Verifying Removal (`DELETE` + `F5`)](#case-5-deleting-an-employee--verifying-removal-delete--f5)

## Features Implemented

- **JWT Authentication & Route Protection:** Connected login to `/api/Auth/login` using `AuthService`, stored the JWT in `localStorage`, and wired `authGuard` and `authInterceptor` to attach the bearer token to API requests.
- **Full REST CRUD Service Layer:** Connected `EmployeeService` via `HttpClient` for `GET`, `POST`, `PUT`, and `DELETE` operations with `search` and `page` query parameters.
- **Reactive Forms & UI States:** Built Reactive Forms with validation, edit mode, delete confirmation, and `Loading / Empty / Error` states.
- **Pinned Port `4200` & Production SSR Build:** Configured `angular.json` with a `spa` dev target and allowed hosts (`localhost`, `127.0.0.1`), and verified final bundle generation via `npx ng build`.

## Tech Stack

- **Angular** (Standalone Components, Router, Reactive Forms, HttpClient, SSR)
- **TypeScript & RxJS**
- **ASP.NET Core Web API & JWT** (`Week-05/EmployeeManagement.API` on `http://localhost:5008`)
- **Node.js & Express** (Angular SSR Server on `http://localhost:4200`)
- **HTML5 & CSS3**

## Project Structure

```text
Fullstack-internship/
├── Week-05/
│   └── EmployeeManagement.API/            # ASP.NET Core Web API (port 5008, CORS: AllowAngular)
└── Week-07/
    └── internship-hr-ui/
        ├── src/
        │   ├── app/
        │   │   ├── guards/              # authGuard
        │   │   ├── interceptors/        # authInterceptor (attaches Bearer token)
        │   │   ├── models/              # Employee & auth TypeScript interfaces
        │   │   ├── pages/
        │   │   │   ├── dashboard/
        │   │   │   ├── employees/       # Search, pagination, Reactive Form CRUD
        │   │   │   └── login/           # Email & password sign-in form
        │   │   ├── services/            # AuthService & EmployeeService
        │   │   ├── app.config.ts
        │   │   ├── app.routes.ts
        │   │   └── app.ts
        │   ├── index.html
        │   ├── main.ts
        │   ├── main.server.ts
        │   └── server.ts                # Express SSR entry point
        ├── dist/
        │   └── internship-hr-ui/
        │       └── server/server.mjs    # Compiled SSR server output
        ├── angular.json
        ├── package.json
        └── README.md
```

## Cleanup Before Pushing to GitHub

Before committing and pushing Week 07 to `Abdalrhmanalzokimi/FullStack-Internship`, verify the following:

1. **Exclude Build & Dependency Artifacts:** Confirm `node_modules/` and `.angular/` are excluded via `.gitignore`, and check whether `dist/` should remain untracked before committing.
2. **Avoid Hardcoded Secrets & Leftover Test Data:** Keep local development endpoints (`http://localhost:5008` and `http://localhost:4200`) and remove any test employee records left in the database.

## Prerequisites

Before running the project, make sure you have:

1. **.NET SDK** (for `Week-05/EmployeeManagement.API` on `http://localhost:5008`)
2. **Node.js** (v20+ recommended) & **npm**
3. **PowerShell** (on Windows) or a Unix-compatible terminal

## Getting Started (Step-by-Step)

### 1. Start the Backend API (`Week-05`)

Run `EmployeeManagement.API` on `http://localhost:5008` with the `AllowAngular` CORS policy enabled for `http://localhost:4200`.

### 2. Build the Angular Application

```powershell
cd "C:\Users\jaber\Desktop\Fullstack-internship\Week-07\internship-hr-ui"
$env:ComSpec = "$env:SystemRoot\System32\cmd.exe"
npx ng build
```

### 3. Run the SSR Server on Port `4200`

```powershell
$env:PORT = "4200"
$env:NG_ALLOWED_HOSTS = "localhost,127.0.0.1"
node dist/internship-hr-ui/server/server.mjs
```

Once you see `Node Express server listening on http://localhost:4200`, open your browser and navigate to:

`http://localhost:4200`

## Application Routes Overview

| Route | Component | Description |
| :--- | :--- | :--- |
| `/login` | `Login` | Authenticates against `/api/Auth/login` and stores the JWT in `localStorage` |
| `/dashboard` | `Dashboard` | Displays the HR Portal welcome overview after signing in |
| `/employees` | `Employees` | Displays searchable/paginated employees with create, edit, and delete flows |

## Complete Walkthrough & Real Examples

Follow these 5 steps in the browser (`http://localhost:4200`) while `EmployeeManagement.API` is running on `http://localhost:5008`.

### Case 1: Authenticated Login Flow & Session Storage (`/login`)

**Goal:** Verify JWT authentication and protected navigation.

1. Navigate to `http://localhost:4200/login`.
2. Sign in with `admin@employeemanagement.local` / `Admin@12345`.

**Expected Result:**

- `AuthService` stores the JWT in `localStorage`, and `authInterceptor` attaches it to subsequent API requests.

### Case 2: Viewing & Searching Employees (`GET` + `200 OK`)

**Goal:** Verify table rendering, `Loading...` resolution, and server search.

1. Open `/employees` and confirm the table loads without remaining stuck on `Loading...`.
2. Enter an existing employee name or email in **Search by name or email** and click **Search**.

**Expected Result:**

- The request returns `200 OK` and filters the displayed rows.

### Case 3: Adding an Employee & Verifying Persistence (`POST` + `F5`)

**Goal:** Confirm new records are persisted in the backend database rather than only in memory.

1. Fill in **Full Name**, **Email**, and the numeric fields, then click **Add**.
2. Press `F5` to reload `/employees`.

**Expected Result:**

- The newly added employee appears in the table both before and after `F5`.

### Case 4: Updating an Employee & Verifying Persistence (`PUT` + `F5`)

**Goal:** Confirm edits survive a full page reload.

1. Edit the test employee record and save changes.
2. Press `F5`.

**Expected Result:**

- The updated fields remain visible after reloading.

### Case 5: Deleting an Employee & Verifying Removal (`DELETE` + `F5`)

**Goal:** Confirm deletion removes the record permanently.

1. Delete the test employee record.
2. Press `F5`.

**Expected Result:**

- The deleted employee does not reappear after reloading.