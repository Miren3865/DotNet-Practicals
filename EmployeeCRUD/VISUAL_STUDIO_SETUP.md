# Visual Studio 2022 Setup Guide

## Complete Step-by-Step Instructions

### Prerequisites
- Visual Studio 2022 (Community, Professional, or Enterprise)
- .NET 8.0 SDK
- SQL Server (LocalDB, Express, or Developer Edition)
- SQL Server Management Studio (SSMS)

### Step 1: Create the Database

1. **Open SQL Server Management Studio (SSMS)**
   - Connect to your SQL Server instance: `Lenovo_Gaming\SQLEXPRESS`
   - Right-click on "Databases" → "New Query"

2. **Execute the Database Script**
   - Open the `DatabaseScript.sql` file from the project
   - Copy and paste the entire script into the query window
   - Click "Execute" (F5) to run the script
   - Verify that the `EmployeeManagement` database and `Employees` table are created

3. **Verify Sample Data**
   - Run: `SELECT * FROM Employees;`
   - You should see 5 sample employee records

### Step 2: Open the Project in Visual Studio 2022

1. **Launch Visual Studio 2022**
2. **Open the Project**
   - Click "Open a project or solution"
   - Navigate to the project folder: `C:\5TH Sem\Elective(.NET)\Practicals\Practical-6`
   - Select `EmployeeCRUD.csproj`
   - Click "Open"

3. **Wait for Project Loading**
   - Visual Studio will load the project and restore NuGet packages automatically
   - Wait for the "Package restore completed" message

### Step 3: Verify Project Structure

Ensure the following files are present in Solution Explorer:
```
EmployeeCRUD
├── Controllers
│   └── EmployeeController.cs
├── Data
│   └── ApplicationDbContext.cs
├── Models
│   └── Employee.cs
├── Views
│   ├── Employee
│   │   ├── Index.cshtml
│   │   ├── Details.cshtml
│   │   ├── Create.cshtml
│   │   ├── Edit.cshtml
│   │   └── Delete.cshtml
│   └── Shared
│       ├── _Layout.cshtml
│       ├── _ViewImports.cshtml
│       ├── _ViewStart.cshtml
│       └── _ValidationScriptsPartial.cshtml
├── wwwroot
│   ├── css
│   │   └── site.css
│   └── js
│       └── site.js
├── Properties
│   └── launchSettings.json
├── appsettings.json
├── Program.cs
└── EmployeeCRUD.csproj
```

### Step 4: Configure Entity Framework Migrations

1. **Open Package Manager Console**
   - Go to Tools → NuGet Package Manager → Package Manager Console

2. **Run Migration Commands**
   ```powershell
   Add-Migration InitialCreate
   Update-Database
   ```

3. **Verify Migration Success**
   - Check that no errors occurred
   - The database should now have the `__EFMigrationsHistory` table

### Step 5: Update Connection String (if needed)

1. **Open appsettings.json**
2. **Verify Connection String**
   ```json
   "DefaultConnection": "Data Source=Lenovo_Gaming\\SQLEXPRESS;Initial Catalog=EmployeeManagement;Encrypt=False;Integrated Security=True;MultipleActiveResultSets=True"
   ```

3. **Update if Different**
   - If your SQL Server instance name is different, update the `Data Source` part
   - If you're using SQL Server Authentication, update the connection string accordingly

### Step 6: Build the Project

1. **Build the Solution**
   - Press `Ctrl+Shift+B` or go to Build → Build Solution
   - Ensure there are no compilation errors
   - Fix any errors if they appear

### Step 7: Run the Application

1. **Set Startup Project**
   - Right-click on `EmployeeCRUD` project in Solution Explorer
   - Select "Set as Startup Project"

2. **Run the Application**
   - Press `F5` or click the "Start" button (green play button)
   - The application will compile and launch in your default browser
   - You should see the Employee Management System homepage

### Step 8: Test All CRUD Operations

1. **View Employee List**
   - The homepage should display all employees in a table
   - You should see 5 sample employees

2. **Create New Employee**
   - Click "Add New Employee"
   - Fill in the form with valid data
   - Click "Create Employee"
   - Verify the employee appears in the list

3. **View Employee Details**
   - Click "Details" on any employee
   - Verify all information is displayed correctly

4. **Edit Employee**
   - Click "Edit" on any employee
   - Modify some information
   - Click "Update Employee"
   - Verify changes are saved

5. **Delete Employee**
   - Click "Delete" on any employee
   - Confirm the deletion
   - Verify the employee is removed from the list

### Troubleshooting Common Issues

#### Issue 1: Database Connection Error
**Error**: "Cannot open database 'EmployeeManagement'"
**Solution**:
- Verify SQL Server is running
- Check connection string in appsettings.json
- Ensure database exists (run DatabaseScript.sql)

#### Issue 2: Migration Errors
**Error**: "No database provider has been configured"
**Solution**:
- Delete the `Migrations` folder
- Run `Add-Migration InitialCreate` again
- Run `Update-Database`

#### Issue 3: Package Restore Issues
**Error**: "Package restore failed"
**Solution**:
- Right-click project → "Restore NuGet Packages"
- Or go to Tools → NuGet Package Manager → Package Manager Console
- Run: `Update-Package -reinstall`

#### Issue 4: Compilation Errors
**Error**: "The type or namespace name 'EmployeeCRUD' could not be found"
**Solution**:
- Clean and rebuild the solution
- Check that all files are in the correct folders
- Verify namespace declarations

#### Issue 5: Runtime Errors
**Error**: "Object reference not set to an instance of an object"
**Solution**:
- Check that the database connection is working
- Verify Entity Framework is properly configured
- Check that the database has data

### Expected Results

After successful setup, you should have:

1. **Working Web Application** running on `https://localhost:7000` or `http://localhost:5000`
2. **Employee List Page** showing all employees
3. **Functional CRUD Operations**:
   - Create new employees
   - View employee details
   - Edit existing employees
   - Delete employees
4. **Form Validation** working on both client and server side
5. **Responsive Design** that works on different screen sizes

### Next Steps

1. **Customize the Application**:
   - Modify the UI styling
   - Add more validation rules
   - Implement search and filtering
   - Add pagination

2. **Deploy the Application**:
   - Publish to Azure
   - Deploy to IIS
   - Use Docker containers

3. **Add More Features**:
   - User authentication
   - Role-based authorization
   - File upload for employee photos
   - Export to Excel/PDF

### Support

If you encounter any issues not covered in this guide:
1. Check the Visual Studio Output window for detailed error messages
2. Verify all prerequisites are installed
3. Ensure the database is properly configured
4. Check the browser developer tools for client-side errors
