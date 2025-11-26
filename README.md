## Task Management API – ASP.NET Core Web API (JWT + EF Core)

- Task Management API is a simple and clean REST API built with ASP.NET Core Web API, Entity Framework Core, and JWT Authentication.
It allows users to register, log in, and manage their personal tasks securely.

## Features

- User registration & login

- JWT-based authentication

- Create, update, delete tasks

- Mark tasks as completed

- Role: authenticated user

- Swagger UI API documentation

- Secure endpoints (Auth required)

- SQLite or SQL Server support

## Prerequisites

- .NET 8 or .NET 9 SDK

- SQL Server or SQLite (optional)

- Postman / Swagger (for testing)

## Installation

1. Clone the repository

``` git clone https://github.com/<your-username>/TaskManagementAPI.git
cd TaskManagementAPI
```
2. Restore dependencies
dotnet restore

3. Configure database (appsettings.json)
```
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=tasks.db"
  },
  "JwtSettings": {
    "Key": "your-secret-key-here",
    "Issuer": "TaskApi",
    "Audience": "TaskApiUsers",
    "ExpiryMinutes": 60
  }
}
```
4. Run migrations
dotnet ef database update

5. Run the API
dotnet run

## How It Works
- Authentication Flow

- Register a new user

- Login to receive a JWT

- Use the JWT in headers to access protected endpoints

- Task Management Flow

- Create tasks

- Update or delete tasks

- Mark tasks as completed

- Get all your tasks

- Swagger UI automatically provides a JWT input box for testing secured endpoints.

## API Endpoints :
```
 - Authentication

 POST	/api/auth/register	Register a new user

 POST	/api/auth/login	Login & receive JWT

 - Tasks (Requires JWT)

 GET	/api/tasks	Get all tasks for current user

 POST	/api/tasks	Create a new task

 PUT	/api/tasks/{id}	Update a task

 PATCH	/api/tasks/{id}/complete	Mark task as completed

 DELETE	/api/tasks/{id}	Delete a task
```
## Security Features

- Password hashing using ASP.NET Identity

- JWT token generation with expiry

- Authorization middleware

- User-specific task isolation

- Validations & error handling
