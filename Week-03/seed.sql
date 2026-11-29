USE EmployeeManagement;
GO

INSERT INTO Departments (Name)
VALUES
    (N'Information Technology'),
    (N'Human Resources'),
    (N'Quality Assurance');
GO

INSERT INTO JobPositions (Title)
VALUES
    (N'Software Engineer'),
    (N'Backend Developer'),
    (N'HR Specialist'),
    (N'QA Engineer');
GO

INSERT INTO Employees (FullName, Email, DepartmentId, JobPositionId)
VALUES
    (N'Tariq Mansour',   N'tariq.mansour@company.com',   1, 1),
    (N'Lina Haddad',     N'lina.haddad@company.com',     1, 2),
    (N'Omar Khatib',     N'omar.khatib@company.com',     1, 1),
    (N'Noor Smadi',      N'noor.smadi@company.com',      1, 2),
    (N'Zaid Jarrah',     N'zaid.jarrah@company.com',     1, 1),
    (N'Maya Qasem',      N'maya.qasem@company.com',      1, 2),
    (N'Fadi Nabulsi',    N'fadi.nabulsi@company.com',    1, 1),
    (N'Dina Darwish',    N'dina.darwish@company.com',    2, 3),
    (N'Rami Tamimi',     N'rami.tamimi@company.com',     2, 3),
    (N'Hala Zuabi',      N'hala.zuabi@company.com',      2, 3),
    (N'Sami Barakat',    N'sami.barakat@company.com',    2, 3),
    (N'Yara Hijazi',     N'yara.hijazi@company.com',     2, 3),
    (N'Bilal Abbasi',    N'bilal.abbasi@company.com',    2, 3),
    (N'Reem Salameh',    N'reem.salameh@company.com',    3, 4),
    (N'Karim Odeh',      N'karim.odeh@company.com',      3, 4),
    (N'Jana Farraj',     N'jana.farraj@company.com',     3, 4),
    (N'Hassan Awawdeh',  N'hassan.awawdeh@company.com',  3, 4),
    (N'Sanaa Khoury',    N'sanaa.khoury@company.com',    3, 4),
    (N'Majd Shhadeh',    N'majd.shhadeh@company.com',    3, 4),
    (N'Aya Abu Zaid',    N'aya.abuzaid@company.com',     1, 2);
GO