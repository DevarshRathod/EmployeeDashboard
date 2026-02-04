CREATE TABLE Departments (
    DepartmentId INT IDENTITY PRIMARY KEY,
    DepartmentName NVARCHAR(100) NOT NULL,
    LocationId INT
);

CREATE TABLE Employees (
    EmployeeId INT IDENTITY PRIMARY KEY,
    FirstName NVARCHAR(100),
    LastName NVARCHAR(100),
    Email NVARCHAR(150),
    PhoneNumber NVARCHAR(20),
    HireDate DATE,
    JobId NVARCHAR(50),
    Salary DECIMAL(10,2),
    ManagerId INT,
    DepartmentId INT NOT NULL,
    CONSTRAINT FK_Employees_Departments
        FOREIGN KEY (DepartmentId) REFERENCES Departments(DepartmentId)
);
