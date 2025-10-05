-- Create Database
CREATE DATABASE EmployeeManagement;
GO

-- Use the database
USE EmployeeManagement;
GO

-- Create Employees table
CREATE TABLE Employees (
    Id int IDENTITY(1,1) PRIMARY KEY,
    Name nvarchar(100) NOT NULL,
    Department nvarchar(50) NOT NULL,
    Designation nvarchar(50) NOT NULL,
    Email nvarchar(255) NOT NULL,
    Salary decimal(18,2) NOT NULL
);
GO

-- Insert sample data
INSERT INTO Employees (Name, Department, Designation, Email, Salary) VALUES
('John Doe', 'IT', 'Software Developer', 'john.doe@company.com', 75000.00),
('Jane Smith', 'HR', 'HR Manager', 'jane.smith@company.com', 65000.00),
('Mike Johnson', 'Finance', 'Financial Analyst', 'mike.johnson@company.com', 70000.00),
('Sarah Wilson', 'Marketing', 'Marketing Specialist', 'sarah.wilson@company.com', 60000.00),
('David Brown', 'IT', 'Senior Developer', 'david.brown@company.com', 85000.00);
GO

-- Verify the data
SELECT * FROM Employees;
GO
