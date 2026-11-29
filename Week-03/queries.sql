USE EmployeeManagement;
GO

SELECT Id, FullName, Email
FROM Employees
WHERE DepartmentId = 1;

SELECT Id, FullName, Email
FROM Employees
WHERE FullName LIKE N'M%' OR FullName LIKE N'N%';

SELECT Id, FullName, Email
FROM Employees
WHERE FullName LIKE N'%Abu%';

SELECT Id, FullName, JobPositionId
FROM Employees
WHERE JobPositionId IN (1, 2);

SELECT Id, FullName, Email
FROM Employees
WHERE Id BETWEEN 5 AND 12
  AND Email IS NOT NULL;

--****2****

SELECT e.FullName, e.Email, d.Name AS DepartmentName
FROM Employees AS e
INNER JOIN Departments AS d ON e.DepartmentId = d.Id;

SELECT e.FullName, jp.Title AS JobTitle
FROM Employees AS e
INNER JOIN JobPositions AS jp ON e.JobPositionId = jp.Id;

SELECT e.Id, e.FullName, e.Email, d.Name AS DepartmentName, jp.Title AS JobTitle
FROM Employees AS e
INNER JOIN Departments AS d ON e.DepartmentId = d.Id
INNER JOIN JobPositions AS jp ON e.JobPositionId = jp.Id;

SELECT d.Name AS DepartmentName, e.FullName AS EmployeeName
FROM Departments AS d
LEFT JOIN Employees AS e ON d.Id = e.DepartmentId;

SELECT e.FullName, e.Email, jp.Title AS JobTitle
FROM Employees AS e
INNER JOIN Departments AS d ON e.DepartmentId = d.Id
INNER JOIN JobPositions AS jp ON e.JobPositionId = jp.Id
WHERE d.Name = N'Quality Assurance';

--*****3*****

SELECT COUNT(*) AS TotalEmployees
FROM Employees;

SELECT d.Name AS DepartmentName, COUNT(e.Id) AS EmployeesCount
FROM Departments AS d
LEFT JOIN Employees AS e ON d.Id = e.DepartmentId
GROUP BY d.Name;

SELECT jp.Title AS JobTitle, COUNT(e.Id) AS EmployeesCount
FROM JobPositions AS jp
LEFT JOIN Employees AS e ON jp.Id = e.JobPositionId
GROUP BY jp.Title;

SELECT d.Name AS DepartmentName, COUNT(e.Id) AS EmployeesCount
FROM Departments AS d
INNER JOIN Employees AS e ON d.Id = e.DepartmentId
GROUP BY d.Name
HAVING COUNT(e.Id) >= 6;

SELECT d.Name AS DepartmentName, MIN(e.Id) AS FirstEmployeeId, MAX(e.Id) AS LastEmployeeId
FROM Departments AS d
INNER JOIN Employees AS e ON d.Id = e.DepartmentId
GROUP BY d.Name;

--****4****

SELECT Id, FullName, Email
FROM Employees
ORDER BY FullName ASC;

SELECT TOP (5) Id, FullName, Email
FROM Employees
ORDER BY Id DESC;

SELECT FullName, Email
FROM Employees
WHERE DepartmentId = (
    SELECT Id FROM Departments WHERE Name = N'Human Resources'
);

SELECT Name AS EmptyDepartments
FROM Departments
WHERE Id NOT IN (
    SELECT DISTINCT DepartmentId FROM Employees
);

UPDATE Employees
SET Email = N'tariq.m.updated@company.com'
WHERE Id = 1;

GO
