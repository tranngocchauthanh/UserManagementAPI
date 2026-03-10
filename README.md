# User Management API

A RESTful Web API built with ASP.NET Core (.NET 8) for managing users.

## Features

- **CRUD Endpoints** — GET, POST, PUT, DELETE for user management
- **Input Validation** — validates name, email format, and age range
- **Logging Middleware** — logs every request method, path, status code, and duration
- **Authentication Middleware** — API key validation via `X-API-Key` header
- **Swagger UI** — interactive API documentation at `/swagger`

## Getting Started

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download)

### Run the project
```bash
dotnet restore
dotnet run
```

Open your browser at: `http://localhost:5000/swagger`

## API Endpoints

| Method | Endpoint       | Description          |
|--------|----------------|----------------------|
| GET    | /users         | Get all users        |
| GET    | /users/{id}    | Get user by ID       |
| POST   | /users         | Create a new user    |
| PUT    | /users/{id}    | Update a user        |
| DELETE | /users/{id}    | Delete a user        |

## Authentication

All endpoints (except Swagger UI) require an API key header:

```
X-API-Key: secret-api-key-123
```

## Request Body (POST / PUT)

```json
{
  "name": "Alice Johnson",
  "email": "alice@example.com",
  "age": 28
}
```

## Validation Rules

- `name` — required, minimum 2 characters
- `email` — required, must contain `@` and `.`
- `age` — required, must be between 1 and 120

## Middleware

1. **Logging Middleware** — logs request method, path, timestamp, response status, and processing duration
2. **API Key Authentication Middleware** — rejects requests without a valid `X-API-Key` header with `401 Unauthorized`
