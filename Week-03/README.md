# Week 03 – SQL Server Database & Queries

## Overview
This folder contains the SQL Server database schema, seed data, 20 analytical queries, a database view, and a stored procedure for the **EmployeeManagement** system.

## Files Included
* `schema.sql` – Creates the `EmployeeManagement` database, tables (`Departments`, `JobPositions`, `Employees`) with primary, foreign, and unique constraints, the view (`vw_EmployeeDetails`), and the stored procedure (`usp_GetEmployeesByDepartment`).
* `seed.sql` – Inserts initial departments, job positions, and 20 sample employee records.
* `queries.sql` – Contains 20 queries covering filtering, joins, aggregations (`GROUP BY` / `HAVING`), sorting, subqueries, and safe updates.
* `ERD.png` – Entity-Relationship Diagram showing the relationships between the three tables.

## Execution Order
1. Run `schema.sql` in SQL Server Management Studio (SSMS) to create the database and objects.
2. Run `seed.sql` to populate the tables with sample data.
3. Run `queries.sql` to test all 20 queries.
4. Test the view and stored procedure:
   ```sql
   SELECT * FROM vw_EmployeeDetails;
   EXEC usp_GetEmployeesByDepartment @DepartmentId = 1;