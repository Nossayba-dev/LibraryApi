# LibraryApi

A REST API for managing a library (authors, books, members and loans), built with ASP.NET Core to practise C# and backend best practices.

## Tech stack

- .NET 10 / ASP.NET Core Web API
- Entity Framework Core
- PostgreSQL
- Swagger (Swashbuckle)

## Features

- [x] Authors CRUD with DTOs and async queries
- [ ] Books CRUD
- [ ] Validation and global error handling
- [ ] Pagination, filtering and sorting
- [ ] Loans (borrow / return) with business rules
- [ ] JWT authentication and roles
- [ ] Unit and integration tests
- [ ] Docker

## Getting started

1. Clone the repo
2. Set the connection string with user-secrets:
   ```bash
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Database=LibraryDb;Username=postgres;Password=yourpassword"
   ```
3. Apply the migrations:
   ```bash
   dotnet ef database update
   ```
4. Run the project and open `/swagger`

## Endpoints

| Method | Route | Description |
|---|---|---|
| GET | /api/Authors | Get all authors with their books |
| GET | /api/Authors/{id} | Get one author |
| POST | /api/Authors | Create an author |
| PUT | /api/Authors/{id} | Update an author |
| DELETE | /api/Authors/{id} | Delete an author |

*(coming soon: Books, Loans, Auth)*