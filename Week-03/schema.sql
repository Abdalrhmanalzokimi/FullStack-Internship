CREATE DATABASE EmployeeManagement;
GO

USE EmployeeManagement;
GO

CREATE TABLE Departments (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL UNIQUE
);
GO

CREATE TABLE JobPositions (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(120) NOT NULL UNIQUE
);
GO

CREATE TABLE Employees (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(150) NOT NULL,
    Email NVARCHAR(150) NOT NULL UNIQUE,
    DepartmentId INT NOT NULL,
    JobPositionId INT NOT NULL,
    CONSTRAINT FK_Employees_Departments
        FOREIGN KEY (DepartmentId) REFERENCES Departments(Id),
    CONSTRAINT FK_Employees_JobPositions
        FOREIGN KEY (JobPositionId) REFERENCES JobPositions(Id)
);
GO

CREATE OR ALTER VIEW vw_EmployeeDetails
AS
SELECT
    e.Id AS EmployeeId,
    e.FullName,
    e.Email,
    d.Name AS DepartmentName,
    jp.Title AS JobTitle
FROM Employees AS e
INNER JOIN Departments AS d
    ON e.DepartmentId = d.Id
INNER JOIN JobPositions AS jp
    ON e.JobPositionId = jp.Id;
GO

CREATE OR ALTER PROCEDURE usp_GetEmployeesByDepartment
    @DepartmentId INT
AS
BEGIN
    SELECT
        e.Id AS EmployeeId,
        e.FullName,
        e.Email,
        d.Name AS DepartmentName,
        jp.Title AS JobTitle
    FROM Employees AS e
    INNER JOIN Departments AS d
        ON e.DepartmentId = d.Id
    INNER JOIN JobPositions AS jp
        ON e.JobPositionId = jp.Id
    WHERE e.DepartmentId = @DepartmentId;
END;
GO