# Employee Management System - ASP.NET Core MVC CRUD

A complete ASP.NET Core MVC application for managing employee information with SQL Server database integration.

## Features

- ✅ Complete CRUD operations (Create, Read, Update, Delete)
- ✅ SQL Server database integration
- ✅ Data validation with Data Annotations
- ✅ Responsive Bootstrap UI
- ✅ Entity Framework Core
- ✅ Model-View-Controller architecture

## Prerequisites

- Visual Studio 2022
- .NET 8.0 SDK
- SQL Server (LocalDB or Express)
- SQL Server Management Studio (SSMS)

## Step-by-Step Setup Instructions

### Step 1: Create the Database

1. Open SQL Server Management Studio (SSMS)
2. Connect to your SQL Server instance (`Lenovo_Gaming\SQLEXPRESS`)
3. Open the `DatabaseScript.sql` file
4. Execute the script to create the `EmployeeManagement` database and `Employees` table
5. Verify the database and sample data are created successfully

### Step 2: Open the Project in Visual Studio 2022

1. Open Visual Studio 2022
2. Click "Open a project or solution"
3. Navigate to the project folder and select `EmployeeCRUD.csproj`
4. Click "Open"

### Step 3: Restore NuGet Packages

1. Right-click on the project in Solution Explorer
2. Select "Restore NuGet Packages"
3. Wait for the packages to be restored

### Step 4: Update Connection String (if needed)

1. Open `appsettings.json`
2. Verify the connection string matches your SQL Server instance:
   ```json
   "DefaultConnection": "Data Source=Lenovo_Gaming\\SQLEXPRESS;Initial Catalog=EmployeeManagement;Encrypt=False;Integrated Security=True;MultipleActiveResultSets=True"
   ```

### Step 5: Run Entity Framework Migrations

1. Open Package Manager Console (Tools → NuGet Package Manager → Package Manager Console)
2. Run the following commands:
   ```powershell
   Add-Migration InitialCreate
   Update-Database
   ```

### Step 6: Build and Run the Application

1. Press `F5` or click the "Start" button
2. The application will open in your default browser
3. You should see the Employee Management System homepage

## Project Structure

```
EmployeeCRUD/
├── Controllers/
│   └── EmployeeController.cs
├── Data/
│   └── ApplicationDbContext.cs
├── Models/
│   └── Employee.cs
├── Views/
│   ├── Employee/
│   │   ├── Index.cshtml
│   │   ├── Details.cshtml
│   │   ├── Create.cshtml
│   │   ├── Edit.cshtml
│   │   └── Delete.cshtml
│   └── Shared/
│       ├── _Layout.cshtml
│       ├── _ViewImports.cshtml
│       ├── _ViewStart.cshtml
│       └── _ValidationScriptsPartial.cshtml
├── wwwroot/
│   ├── css/
│   │   └── site.css
│   └── js/
│       └── site.js
├── appsettings.json
├── Program.cs
├── EmployeeCRUD.csproj
└── DatabaseScript.sql
```

## Database Schema

The `Employees` table has the following structure:

| Column | Type | Constraints |
|--------|------|-------------|
| Id | int | Primary Key, Identity |
| Name | nvarchar(100) | Not Null |
| Department | nvarchar(50) | Not Null |
| Designation | nvarchar(50) | Not Null |
| Email | nvarchar(255) | Not Null |
| Salary | decimal(18,2) | Not Null |

## Features Overview

### 1. Employee List (Index)
- Displays all employees in a responsive table
- Shows Name, Department, Designation, Email, and Salary
- Action buttons for Details, Edit, and Delete
- "Add New Employee" button

### 2. Employee Details
- Shows complete employee information
- Action buttons for Edit, Back to List, and Delete

### 3. Create Employee
- Form with validation for all required fields
- Client-side and server-side validation
- Success message after creation

### 4. Edit Employee
- Pre-populated form with existing employee data
- Same validation as Create form
- Success message after update

### 5. Delete Employee
- Confirmation page showing employee details
- Warning message before deletion
- Success message after deletion

## Validation Rules

- **Name**: Required, max 100 characters
- **Department**: Required, max 50 characters
- **Designation**: Required, max 50 characters
- **Email**: Required, valid email format
- **Salary**: Required, positive number

## Troubleshooting

### Common Issues:

1. **Database Connection Error**
   - Verify SQL Server is running
   - Check connection string in `appsettings.json`
   - Ensure database exists

2. **Migration Errors**
   - Delete the `Migrations` folder
   - Run `Add-Migration InitialCreate` again
   - Run `Update-Database`

3. **Package Restore Issues**
   - Clear NuGet cache
   - Restart Visual Studio
   - Manually restore packages

## Testing the Application

1. **Create Employee**: Click "Add New Employee" and fill the form
2. **View Employee**: Click "Details" on any employee
3. **Edit Employee**: Click "Edit" and modify information
4. **Delete Employee**: Click "Delete" and confirm deletion
5. **List Employees**: View all employees on the main page

## Screenshots

The application includes:
- Responsive design that works on desktop and mobile
- Bootstrap styling for professional appearance
- Form validation with error messages
- Success/error notifications
- Confirmation dialogs for delete operations

## Technologies Used

- ASP.NET Core 8.0 MVC
- Entity Framework Core 8.0
- SQL Server
- Bootstrap 5
- jQuery Validation
- Razor Pages
- C# 12.0
