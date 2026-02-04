INSERT INTO Departments (DepartmentName, LocationId)
VALUES
('Human Resources', 1),
('Information Technology', 2),
('Finance', 3),
('Sales', 4),
('Marketing', 5),
('Operations', 6);


INSERT INTO Employees
(FirstName, LastName, Email, PhoneNumber, HireDate, JobId, Salary, ManagerId, DepartmentId)
VALUES
('Amit','Patel','amit.patel@company.com','9876543210','2016-03-15','HR_MANAGER',95000,NULL,1),
('Rohit','Sharma','rohit.sharma@company.com','9876543211','2015-07-10','IT_MANAGER',120000,NULL,2),
('Neha','Verma','neha.verma@company.com','9876543212','2017-01-20','FIN_MANAGER',110000,NULL,3),
('Suresh','Iyer','suresh.iyer@company.com','9876543213','2016-11-05','SALES_MANAGER',105000,NULL,4),
('Pooja','Mehta','pooja.mehta@company.com','9876543214','2018-06-18','MKT_MANAGER',98000,NULL,5),
('Kunal','Joshi','kunal.joshi@company.com','9876543215','2017-09-12','OPS_MANAGER',102000,NULL,6);


DECLARE @i INT = 1;

WHILE @i <= 94
BEGIN
    INSERT INTO Employees
    (
        FirstName,
        LastName,
        Email,
        PhoneNumber,
        HireDate,
        JobId,
        Salary,
        ManagerId,
        DepartmentId
    )
    VALUES
    (
        CONCAT('Employee', @i),
        CONCAT('User', @i),
        CONCAT('employee', @i, '@company.com'),
        CONCAT('90000', FORMAT(@i, '0000')),
        DATEADD(DAY, -(@i * 15), GETDATE()),
        CASE 
            WHEN @i % 6 = 1 THEN 'HR_EXEC'
            WHEN @i % 6 = 2 THEN 'IT_DEV'
            WHEN @i % 6 = 3 THEN 'FIN_EXEC'
            WHEN @i % 6 = 4 THEN 'SALES_EXEC'
            WHEN @i % 6 = 5 THEN 'MKT_EXEC'
            ELSE 'OPS_EXEC'
        END,
        35000 + (@i * 500),
        ((@i % 6) + 1),   -- ManagerId (1–6)
        ((@i % 6) + 1)    -- DepartmentId (1–6)
    );

    SET @i = @i + 1;
END;
