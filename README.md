# Student Management System

A clean and simple ASP.NET Core MVC application for managing student records. This project is designed for beginners learning ASP.NET Core with Entity Framework Core and SQL Server.

## Features

- **Home Dashboard** - Overview with student statistics and quick actions
- **Add New Student** - Form to register new students with validation
- **View All Students** - Table view of all students with search functionality
- **Edit Student Details** - Update existing student information
- **Delete Student Record** - Remove students with confirmation
- **Search Student by Name** - Filter students by name

## Student Fields

- Student ID (Auto-generated)
- Full Name
- Email
- Department
- Phone Number
- Address
- Date of Birth

## Technologies Used

- **ASP.NET Core MVC** - Web framework
- **C#** - Programming language
- **Entity Framework Core** - ORM for database operations
- **SQL Server (LocalDB)** - Database
- **Bootstrap 5** - UI styling
- **Bootstrap Icons** - Icons

## Project Structure

```
StudentManagementSystem/
├── Controllers/
│   ├── HomeController.cs          # Home dashboard controller
│   └── StudentController.cs       # CRUD operations for students
├── Models/
│   └── Student.cs                 # Student model with data annotations
├── Data/
│   └── ApplicationDbContext.cs    # Database context
├── Views/
│   ├── Home/
│   │   └── Index.cshtml           # Home dashboard view
│   ├── Student/
│   │   ├── Index.cshtml           # List all students
│   │   ├── Create.cshtml          # Add new student form
│   │   ├── Edit.cshtml            # Edit student form
│   │   ├── Delete.cshtml          # Delete confirmation
│   │   └── Details.cshtml        # Student details view
│   ├── Shared/
│   │   └── _Layout.cshtml         # Master layout with Bootstrap
│   ├── _ViewImports.cshtml        # Common imports
│   └── _ViewStart.cshtml          # Default layout specification
├── wwwroot/
│   ├── css/                       # Custom CSS files
│   └── js/                        # Custom JavaScript files
├── Program.cs                     # Application entry point
├── appsettings.json               # Configuration settings
└── StudentManagementSystem.csproj # Project dependencies
```

## Prerequisites

- **.NET 10.0 SDK** - Download from [https://dotnet.microsoft.com/download](https://dotnet.microsoft.com/download)
- **SQL Server LocalDB** - Included with Visual Studio or install separately
- **Visual Studio 2022** or **VS Code** (recommended)

## Setup Instructions

### 1. Restore Dependencies

Open a terminal in the project directory and run:

```bash
dotnet restore
```

### 2. Create Database Migration

Generate the initial migration to create the database schema:

```bash
dotnet ef migrations add InitialCreate
```

### 3. Apply Migration to Database

Apply the migration to create the database and tables:

```bash
dotnet ef database update
```

This will create a SQL Server LocalDB database named `StudentManagementDB` with the `Students` table.

### 4. Run the Application

Start the application:

```bash
dotnet run
```

The application will be available at: `https://localhost:5001` or `http://localhost:5000`

## Database Configuration

The database connection string is configured in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=StudentManagementDB;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
```

To use a different SQL Server instance, modify the connection string:

- **Local SQL Server**: `Server=YOUR_SERVER_NAME;Database=StudentManagementDB;Trusted_Connection=True;`
- **SQL Server with credentials**: `Server=YOUR_SERVER_NAME;Database=StudentManagementDB;User Id=YOUR_USERNAME;Password=YOUR_PASSWORD;`

## Usage Guide

### Adding a Student

1. Click "Add Student" in the navigation bar or on the home dashboard
2. Fill in the student details:
   - Full Name (required)
   - Email (required, must be valid email format)
   - Department (required)
   - Phone Number (required, must be valid phone format)
   - Address (required)
   - Date of Birth (required)
3. Click "Create" to save the student

### Viewing Students

1. Click "Students" in the navigation bar
2. All students are displayed in a table
3. Use the search box to filter students by name

### Editing a Student

1. Go to the Students list
2. Click the pencil icon (Edit) next to a student
3. Modify the desired fields
4. Click "Update" to save changes

### Deleting a Student

1. Go to the Students list
2. Click the trash icon (Delete) next to a student
3. Review the confirmation page
4. Click "Delete" to confirm deletion

### Viewing Student Details

1. Go to the Students list
2. Click the eye icon (Details) next to a student
3. View all student information in detail

## Form Validation

The application uses Data Annotations for form validation:

- **Required fields** - All fields are mandatory
- **Email validation** - Ensures valid email format
- **Phone validation** - Ensures valid phone number format
- **String length limits** - Prevents excessively long inputs
- **Date validation** - Ensures valid date format

## MVC Architecture

The project follows the Model-View-Controller pattern:

- **Models** (`Models/Student.cs`) - Represent data and business logic
- **Views** (`Views/`) - Handle the presentation layer (UI)
- **Controllers** (`Controllers/`) - Handle user requests and coordinate between models and views

## Code-First Approach

This project uses Entity Framework Core's Code-First approach:

1. Define the `Student` model class
2. Create `ApplicationDbContext` that inherits from `DbContext`
3. Use migrations to generate the database schema from the model
4. Apply migrations to create/update the database

## Common Issues and Solutions

### Issue: "dotnet ef" command not found

**Solution**: Install the EF Core tools globally:

```bash
dotnet tool install --global dotnet-ef
```

### Issue: SQL Server LocalDB not available

**Solution**: Install SQL Server Express with LocalDB from [Microsoft's website](https://www.microsoft.com/en-us/sql-server/sql-server-downloads)

### Issue: Database connection error

**Solution**: 
- Verify SQL Server is running
- Check the connection string in `appsettings.json`
- Ensure you have proper permissions to create databases

## Future Enhancements

Potential features to add for learning purposes:

- Student photo upload
- Export to Excel/PDF
- Advanced search with multiple filters
- Pagination for large datasets
- User authentication and authorization
- Student enrollment in courses
- Grade management
- Attendance tracking

## License

This project is created for educational purposes. Feel free to use and modify as needed for learning.

## Author

Created as a beginner-friendly ASP.NET Core MVC project for learning purposes.

## Support

For issues or questions about ASP.NET Core, refer to:
- [ASP.NET Core Documentation](https://docs.microsoft.com/aspnet/core)
- [Entity Framework Core Documentation](https://docs.microsoft.com/ef/core)
- [Bootstrap Documentation](https://getbootstrap.com/docs/)
