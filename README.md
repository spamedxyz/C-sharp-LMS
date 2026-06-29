# College Management System

A Windows Forms application for managing students, courses, and registrations in a college database.

## Features

- **Student Management**: Add and view students
- **Course Management**: Add and view courses with credits
- **Registration System**: Register students for courses

## Technology Stack

- **Language**: C#
- **Framework**: .NET Framework 4.7.2
- **UI**: Windows Forms
- **Database**: MySQL
- **ORM**: MySql.Data

## Prerequisites

- Visual Studio 2017 or later
- .NET Framework 4.7.2
- MySQL Server
- MySQL Database named `CollegeDB`

## Database Setup

Create a MySQL database named `CollegeDB` with the following tables:

```sql
CREATE TABLE Students (
    StudentID INT AUTO_INCREMENT PRIMARY KEY,
    Name VARCHAR(100) NOT NULL,
    Email VARCHAR(100)
);

CREATE TABLE Courses (
    CourseID INT AUTO_INCREMENT PRIMARY KEY,
    CourseName VARCHAR(100) NOT NULL,
    Credits INT
);

CREATE TABLE Registrations (
    RegID INT AUTO_INCREMENT PRIMARY KEY,
    StudentID INT,
    CourseID INT,
    DateRegistered DATETIME,
    FOREIGN KEY (StudentID) REFERENCES Students(StudentID),
    FOREIGN KEY (CourseID) REFERENCES Courses(CourseID)
);
```

## Configuration

Update the database connection string in the following files:
- `StudentForm.cs`
- `CourseForm.cs`
- `RegistrationForm.cs`

Replace the connection string with your MySQL credentials:
```csharp
MySqlConnection conn = new MySqlConnection("server=localhost;database=CollegeDB;uid=YOUR_USERNAME;pwd=YOUR_PASSWORD;");
```

## How to Run

1. Open the solution in Visual Studio
2. Restore NuGet packages (if needed)
3. Update connection strings with your database credentials
4. Build the solution (Ctrl+Shift+B)
5. Run the application (F5)

## Usage

1. **Manage Students**: Click "Manage Students" to add and view students
2. **Manage Courses**: Click "Manage Courses" to add and view courses
3. **Register Students**: Click "Register Students" to enroll students in courses

## Security Note

⚠️ **Important**: Do not commit database credentials to version control. Always use environment variables or configuration files outside of source control for sensitive information.
