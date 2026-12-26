# internship-hr-ui — Week 06 (Angular HR Portal Frontend)

A responsive single-page frontend application built with **Angular (Standalone Components & SSR)** for the HR Portal, designed to manage employee records and user login flows with clean routing and service architecture.

This guide walks you step-by-step through setting up the Angular project, running the local SSR server, and testing every view and client-side behavior with practical walkthrough cases.

## Table of Contents

1. [Features Implemented](#features-implemented)
2. [Tech Stack](#tech-stack)
3. [Project Structure](#project-structure)
4. [Cleanup Before Pushing to GitHub](#cleanup-before-pushing-to-github)
5. [Prerequisites](#prerequisites)
6. [Getting Started (Step-by-Step)](#getting-started-step-by-step)
7. [Application Routes Overview](#application-routes-overview)
8. [Complete Walkthrough & Real Examples](#complete-walkthrough--real-examples)
   - [Case 1: Login Flow & Session Storage (`/login`)](#case-1-login-flow--session-storage-login)
   - [Case 2: Navigating the Dashboard (`/dashboard`)](#case-2-navigating-the-dashboard-dashboard)
   - [Case 3: Viewing Employees with API Offline Fallback (`/employees`)](#case-3-viewing-employees-with-api-offline-fallback-employees)
   - [Case 4: Adding a New Employee Record (`/employees`)](#case-4-adding-a-new-employee-record-employees)
   - [Case 5: Removing an Employee Record (`/employees`)](#case-5-removing-an-employee-record-employees)

## Features Implemented

- **Standalone Component Architecture:** Built using modern Angular standalone components (`Login`, `Dashboard`, `Employees`) without legacy `NgModule` boilerplate.
- **Client-Side Routing & Navigation:** Configured `app.routes.ts` with `RouterLink` and `RouterLinkActive` in the top navigation bar for seamless switching between views.
- **Template-Driven Forms (`FormsModule`):** Implemented two-way data binding (`[(ngModel)]`) for user login and adding new employee entries.
- **Service Layer & `HttpClient` Integration:**
  - `AuthService`: Manages login state and session persistence in `localStorage` with SSR-safe guards.
  - `EmployeeService`: Connects to the backend REST endpoint (`/api/employees`) via `HttpClient` and includes an RxJS `catchError` fallback so the UI remains testable even when the backend API is offline.
- **Local SSR Build & Run Script (`serve-ssr.sh`):** Configured a reproducible build and Express SSR launch script listening on `http://127.0.0.1:4200`.

## Tech Stack

- **Angular** (Standalone Components, Router, FormsModule, HttpClient)
- **TypeScript & RxJS**
- **Node.js & Express** (Angular SSR Server)
- **HTML5 & CSS3**

## Project Structure

```text
internship-hr-ui/
├── src/
│   ├── app/
│   │   ├── models/
│   │   │   └── employee.ts                # Employee TypeScript interface
│   │   ├── pages/
│   │   │   ├── dashboard/
│   │   │   │   ├── dashboard.css
│   │   │   │   ├── dashboard.html         # HR Portal landing view
│   │   │   │   └── dashboard.ts
│   │   │   ├── employees/
│   │   │   │   ├── employees.css
│   │   │   │   ├── employees.html         # Add employee form & records table
│   │   │   │   └── employees.ts           # CRUD logic & API offline fallback
│   │   │   └── login/
│   │   │       ├── login.css
│   │   │       ├── login.html             # Email & password login form
│   │   │       └── login.ts               # Form submission & redirect to dashboard
│   │   ├── services/
│   │   │   ├── auth.service.ts            # Local session token management
│   │   │   └── employee.service.ts        # HttpClient calls + RxJS fallback data
│   │   ├── app.config.ts                  # Application providers (Router, HttpClient)
│   │   ├── app.css                        # Top navigation bar & layout styles
│   │   ├── app.html                       # Main shell with navbar & <router-outlet>
│   │   ├── app.routes.ts                  # Route definitions (/login, /dashboard, /employees)
│   │   └── app.ts                         # Root component
│   ├── index.html
│   ├── main.ts
│   ├── main.server.ts
│   └── server.ts                          # Express SSR entry point
├── angular.json
├── package.json
├── serve-ssr.sh                           # Build & start local SSR server script
└── tsconfig.json
```

## Cleanup Before Pushing to GitHub

Before committing and pushing Week 06 to GitHub, verify that build outputs and local dependencies are excluded via `.gitignore`:

1. **Exclude Build & Dependency Artifacts:**
   - `node_modules/`
   - `dist/` and `.angular/` cache folders
2. **Avoid Hardcoded Production URLs or Tokens:**
   - Keep local development API URLs (`http://127.0.0.1:5000/api/employees`) configurable and never commit real JWT tokens or credentials.

## Prerequisites

Before running the project, make sure you have:

1. **Node.js** (v20+ recommended)
2. **Git Bash** (on Windows) or a Unix-compatible terminal to run `./serve-ssr.sh`

## Getting Started (Step-by-Step)

### 1. Clone the Repository

```bash
git clone https://github.com/Abdalrhmanalzokimi/FullStack-Internship.git
cd FullStack-Internship/Week-06/internship-hr-ui
```

### 2. Install Dependencies (If Cloning Fresh)

```bash
npm install
```

### 3. Build and Run the Application

Run the included script inside the `internship-hr-ui` folder to compile the Angular bundles and start the local server:

```bash
./serve-ssr.sh
```

Once you see `Node Express server listening on http://localhost:4200`, open your browser and navigate to:

`http://127.0.0.1:4200`

## Application Routes Overview

| Route | Component | Description |
| :--- | :--- | :--- |
| `/login` | `Login` | Displays the sign-in form and stores a local session token on submit |
| `/dashboard` | `Dashboard` | Displays the HR Portal welcome overview after logging in |
| `/employees` | `Employees` | Displays the employee directory table with add and delete actions |

## Complete Walkthrough & Real Examples

Follow these 5 steps in the browser (`http://127.0.0.1:4200`) to test every screen and interaction.

### Case 1: Login Flow & Session Storage (`/login`)

**Goal:** Verify form validation and navigation upon signing in.

1. Navigate to `http://127.0.0.1:4200/login`.
2. Enter any valid email and password (e.g., `abdalrhman@hr.local` / `Intern@123`) and click **Sign In**.

**Expected Result:**

- `AuthService` saves `hr_token` in browser `localStorage`.
- The router automatically redirects to `/dashboard`.

### Case 2: Navigating the Dashboard (`/dashboard`)

**Goal:** Verify layout rendering and active navigation link highlighting.

1. Confirm the top navigation bar highlights the active route.
2. Click **Employees** in the navigation bar to switch views without a full page reload.

**Expected Result:**

- Smooth client-side transition to `/employees`.

### Case 3: Viewing Employees with API Offline Fallback (`/employees`)

**Goal:** Verify that the Employees page renders default records gracefully even when the backend API is not running.

1. Open `http://127.0.0.1:4200/employees` while the backend API is stopped.

**Expected Result:**

- `EmployeeService.getEmployees()` catches the connection error and returns the fallback record (`Abdalrhman Alzokimi` — `Full Stack Intern`) inside the table.

### Case 4: Adding a New Employee Record (`/employees`)

**Goal:** Test creating a new employee through the top form.

1. Fill in **Full Name**, **Email**, **Department**, and **Job Position** (e.g., `Tariq Mansour`, `tariq@hr.local`, `IT`, `Backend Developer`).
2. Click **Add**.

**Expected Result:**

- The new employee appears immediately as a new row in the table and the form inputs reset.
- If the backend API is offline, a status note (`Added locally (API offline).`) is displayed below the form.

### Case 5: Removing an Employee Record (`/employees`)

**Goal:** Test deleting an employee row from the table.

1. Click the **Delete** button next to any employee row.

**Expected Result:**

- The selected employee is removed immediately from the displayed list.