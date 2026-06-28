# Employee API

ASP.NET Core Web API for a CDAC assignment — Employee CRUD queries with MySQL, Swagger UI, and self-bootstrapping database setup.

## Features

- `EmployeesController` with 5 GET endpoints using `ActionResult<T>`
- Route constraints on URL parameters (`int`, `alpha`, `minlength`, `maxlength`, `range`)
- MySQL via Entity Framework Core (Pomelo)
- Idempotent startup: creates database, tables, and seed data automatically
- Swagger UI at `/swagger`

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- MySQL (Docker example below)

## MySQL (Docker)

```bash
docker run -d --name ecommerce-mysql \
  -e MYSQL_ROOT_PASSWORD=rootpassword \
  -p 3306:3306 \
  mysql:8.0
```

Update `appsettings.json` if your credentials differ:

```json
"DefaultConnection": "Server=localhost;Port=3306;Database=EmployeeDb;User=root;Password=rootpassword;"
```

## Run

```bash
dotnet run
```

- Swagger: http://localhost:5023/swagger/index.html
- API base: http://localhost:5023/api/employees

## API Endpoints

| Method | URL |
|--------|-----|
| GET | `/api/employees` |
| GET | `/api/employees/city/{city}` |
| GET | `/api/employees/{id}` |
| GET | `/api/employees/country/{country}` |
| GET | `/api/employees/country/{country}/state/{state}` |
