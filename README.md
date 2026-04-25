# User Management API

A RESTful Web API built with **ASP.NET Core 8** that demonstrates full CRUD operations, data validation, and custom middleware — developed as part of the *Back-End Development with .NET* course on Coursera.

---

## Features

| Feature | Details |
|---|---|
| **CRUD Endpoints** | GET, POST, PUT, DELETE for `/api/users` |
| **Data Validation** | `[Required]`, `[EmailAddress]`, `[Range]`, `[StringLength]` attributes + duplicate email check |
| **Logging Middleware** | Logs every request method, path, status code, and duration |
| **Auth Middleware** | API key validation via `X-Api-Key` header |
| **Swagger / OpenAPI** | Interactive docs available at `/` when running locally |

---

## Getting Started

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download)

### Run locally
```bash
git clone https://github.com/YOUR_USERNAME/UserManagementAPI.git
cd UserManagementAPI
dotnet run
```

Then open **http://localhost:5000** in your browser for the Swagger UI.

---

## Authentication

All `/api/*` endpoints require the `X-Api-Key` header.

```
X-Api-Key: demo-api-key-12345
```

The key is configured in `appsettings.json`. Requests without a valid key receive **401 Unauthorized**.

---

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/users` | Get all users |
| GET | `/api/users/{id}` | Get user by ID |
| POST | `/api/users` | Create a new user |
| PUT | `/api/users/{id}` | Update an existing user |
| DELETE | `/api/users/{id}` | Delete a user |

### Sample Request Body (POST / PUT)

```json
{
  "name": "Jane Doe",
  "email": "jane@example.com",
  "age": 28,
  "role": "User"
}
```

### Validation Rules
- `name` — required, 2–100 characters
- `email` — required, valid email format, must be unique
- `age` — required, integer between 1–120
- `role` — required

---

## Project Structure

```
UserManagementAPI/
├── Controllers/
│   └── UsersController.cs       # CRUD endpoints
├── Data/
│   └── UserStore.cs             # In-memory data store
├── Middleware/
│   ├── RequestLoggingMiddleware.cs  # Logs all requests
│   └── ApiKeyAuthMiddleware.cs      # API key authentication
├── Models/
│   └── User.cs                  # User model with validation
├── Program.cs                   # App setup, middleware pipeline
└── appsettings.json             # Config (API key, log levels)
```

---

## Middleware Pipeline Order

```
Request →
  [1] Swagger UI (pass-through, no auth)
  [2] RequestLoggingMiddleware  (log start)
  [3] ApiKeyAuthMiddleware      (validate X-Api-Key)
  [4] HTTPS Redirection
  [5] Controllers / Business Logic
  [2] RequestLoggingMiddleware  (log response + duration)
← Response
```

---

## Technologies Used

- ASP.NET Core 8 Web API
- Swashbuckle (Swagger / OpenAPI)
- .NET built-in dependency injection and logging
