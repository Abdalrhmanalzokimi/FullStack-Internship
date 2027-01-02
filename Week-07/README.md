# Week 07 — Angular CRUD & .NET API Integration

Frontend integration of `internship-hr-ui` with `EmployeeManagement.API` (ASP.NET Core + JWT) based on the Week 07 guide.

## What Was Done
- Connected login to `/api/Auth/login` using `AuthService`, stored JWT in `localStorage`, and added `authGuard` + `authInterceptor`.
- Connected `EmployeeService` via `HttpClient` for `GET`, `POST`, `PUT`, and `DELETE` with `search` and `page` parameters.
- Built Reactive Forms with validation, edit mode, delete confirmation, and `Loading / Empty / Error` states.

## Run
1. Enable CORS in `EmployeeManagement.API` for `http://localhost:4200` and run the API.
2. Inside `Week-07/internship-hr-ui`, run `./serve-ssr.sh` and open `http://127.0.0.1:4200`.
