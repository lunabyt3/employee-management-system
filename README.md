# Employee Management System

A web-based employee management system built with ASP.NET Core MVC and C#.

The project demonstrates CRUD operations, responsive web design, Entity Framework Core, SQLite database integration, LINQ-based search, RESTful API development and Swagger API documentation.

## Features

- Employee listing
- Create employee
- Edit employee
- Delete employee
- Search employees
- Server-side model validation
- Responsive web interface
- RESTful API
- Swagger API documentation
- SQLite database
- Entity Framework Core
- LINQ queries

## Technologies

- C#
- ASP.NET Core MVC
- Razor Views
- HTML5
- CSS
- Bootstrap
- Entity Framework Core
- SQLite
- RESTful API
- Swagger

## Architecture

The web application follows the Model-View-Controller (MVC) architecture.

### Model

The `Employee` model represents employee information stored in the database.

### View

Razor Views are used to create the web interface for listing, creating, editing and deleting employees.

### Controller

MVC controllers handle HTTP requests, application flow and communication with the data layer.

## Database

The application uses Entity Framework Core with SQLite.

Employee records are stored in an SQLite database.

## RESTful API

The project also provides RESTful API endpoints.

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/employees` | Get all employees |
| GET | `/api/employees/{id}` | Get employee by ID |
| POST | `/api/employees` | Create employee |
| PUT | `/api/employees/{id}` | Update employee |
| DELETE | `/api/employees/{id}` | Delete employee |

## API Documentation

Swagger UI is available at:

`/swagger`

Swagger can be used to test the RESTful API endpoints.

## Search

The employee list supports searching by:

- Name
- Email
- Department
- Position

Search functionality is implemented using LINQ with Entity Framework Core.

## Responsive Design

The user interface uses Bootstrap responsive layout components and responsive table handling to support desktop and mobile screen sizes.

## How to Run

1. Clone the repository.
2. Open the solution in Visual Studio.
3. Restore NuGet packages.
4. Build the solution.
5. Run the application.
6. Open the Employee Management page.
7. Open `/swagger` to explore the RESTful API.

## Screenshots

### Employee List

![Employee List](screenshots/employee-list.png)

### Employee Form

![Employee Form](screenshots/employee-form.png)

### Swagger API

![Swagger API](screenshots/swagger-api.png)

## Project Structure

```text
EmployeeManagement
│
├── Controllers
├── Data
├── Models
├── Views
├── wwwroot
├── Program.cs
├── appsettings.json
└── README.md