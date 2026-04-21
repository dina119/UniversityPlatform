# Learning Management System (LMS)

A web-based Learning Management System that enables teachers to create and manage courses, upload learning materials, assign coursework, and track student performance through a clean and user-friendly interface.

## Features

- Course management (create, edit, delete)
- Upload educational resources (PDF, Word documents, videos, and more)
- Assignment workflow:
  - Create assignments (file, text, or image)
  - Student submissions (file upload or external link)
  - Grading with feedback and score tracking
- Student enrollment in courses
- Basic dashboard statistics (students count, files count)
- Authentication and authorization using ASP.NET Core Identity

## Prerequisites

Before running the project, make sure the following tools are installed.

### 1. .NET SDK

- Required version: .NET 9.0
- Download: https://dotnet.microsoft.com/download

Verify installation:

```bash
dotnet --version
```

### 2. SQL Server

You can use one of the following:

- SQL Server Express
- SQL Server Developer
- LocalDB (included with Visual Studio)

Download: https://www.microsoft.com/en-us/sql-server/sql-server-downloads

### 3. Visual Studio (Optional, Recommended)

- Visual Studio 2022 or later
- During installation, select:
  - ASP.NET and Web Development

## Setup and Installation

### 1. Clone the repository

```bash
git clone https://github.com/YOUR_USERNAME/YOUR_REPO.git
cd YOUR_REPO
```

### 2. Restore dependencies

```bash
dotnet restore
```

### 3. Configure the database connection

Open `appsettings.json` and update the connection string:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.;Database=LMS_DB;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

### 4. Apply database migrations

```bash
dotnet ef database update
```

### 5. Run the application

```bash
dotnet run
```

Then open the URL shown in the terminal (for example: `https://localhost:xxxx`).

## Default Behavior

- Users are created through the registration page
- Role selection (Teacher or Student) is available during registration

## Project Structure

```text
/Models        -> Domain entities (Course, Assignment, ...)
/Controllers   -> Application logic and request handling
/Views         -> Razor views (UI)
/Data          -> DbContext and Entity Framework configuration
/wwwroot       -> Static assets (CSS, JS, uploads)
```

## Technology Stack

- ASP.NET Core MVC (.NET 9)
- Entity Framework Core
- SQL Server
- ASP.NET Core Identity
- Razor Views

## Author

Developed by Dina Mohamed Abdel-razek

## License

This project is intended for educational purposes.
