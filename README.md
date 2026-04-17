# 💰 Personal Budget Tracker API

A RESTful API built with **ASP.NET Core (.NET 10)** for managing personal finances. Features JWT authentication, Redis caching, and an AI-powered bill scanner that extracts structured data from receipt images.

---

## ✨ Features

- 🔐 **Authentication** — Register, login, logout with JWT access tokens + refresh tokens
- 🚫 **Logout blacklist** — Redis-based middleware blocks reuse of tokens after logout
- 💳 **Transactions** — Full CRUD, scoped per authenticated user
- 🗂️ **Categories** — Organize transactions with budget limits
- 🤖 **AI Bill Scanner** — Upload a receipt image → get structured JSON (store, items, totals) powered by Llama 4 via Groq
- ⚡ **Redis caching** — Cache-aside pattern on read operations with automatic invalidation on writes

---

## ⚙️ Configuration — Required Before Running
### 1. Set up User Secrets (development)

Run this in the project folder:

```bash
dotnet user-secrets init
```

Then set each required value:

```bash
dotnet user-secrets set "ConnectionStrings:context"  "your_sql_server_connection_string"
dotnet user-secrets set "ConnectionStrings:Redis"     "localhost:6379"
dotnet user-secrets set "AppSettings:Key"             "your_jwt_signing_key_min_32_chars"
dotnet user-secrets set "AppSettings:Issuer"          "your_app_name"
dotnet user-secrets set "AppSettings:Audience"        "your_frontend_url_or_app_name"
dotnet user-secrets set "AppSettings:GroqKey"         "your_groq_api_key"
```

### 2. Configuration values explained

| Key | Description | Example |
|-----|-------------|---------|
| `ConnectionStrings:context` | SQL Server connection string | `Server=.;Database=BudgetTracker;Trusted_Connection=True;` |
| `ConnectionStrings:Redis` | Redis connection string | `localhost:6379` |
| `AppSettings:Key` | JWT signing secret — **must be long and random** | `a-very-long-random-string-32-chars+` |
| `AppSettings:Issuer` | JWT issuer name | `BudgetTrackerApp` |
| `AppSettings:Audience` | JWT audience — used in CORS policy too | `http://localhost:3000` |
| `AppSettings:GroqKey` | Groq API key for the AI bill scanner | `gsk_...` |

> 💡 Get a free Groq API key at [console.groq.com](https://console.groq.com)

### 3. `appsettings.json` structure (no real values)

Your `appsettings.json` should look like this — placeholders only:

```json
{
  "ConnectionStrings": {
    "context": "SET_VIA_USER_SECRETS",
    "Redis": "SET_VIA_USER_SECRETS"
  },
  "AppSettings": {
    "Key": "SET_VIA_USER_SECRETS",
    "Issuer": "SET_VIA_USER_SECRETS",
    "Audience": "SET_VIA_USER_SECRETS",
    "GroqKey": "SET_VIA_USER_SECRETS"
  }
}
```

---

## 🚀 Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server (or LocalDB)
- Redis (or [Docker](#running-redis-with-docker))

### Running Redis with Docker

```bash
docker run -d -p 6379:6379 redis
```

### Run the project

```bash
# Restore dependencies
dotnet restore

# Apply database migrations
dotnet ef database update

# Run the API
dotnet run
```

Swagger UI will be available at: `https://localhost:{port}/swagger`

---

## 📡 API Endpoints

### Auth — `/api/Auth`

| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| POST | `/Register` | ❌ | Create a new account |
| POST | `/Login` | ❌ | Login and receive tokens |
| POST | `/RefreshToken` | ❌ | Get a new access token |
| POST | `/Logout` | ✅ | Invalidate current session |

### Transactions — `/api/Transactions`

| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| GET | `/` | ✅ | Get all your transactions |
| GET | `/{id}` | ✅ | Get a transaction by ID |
| POST | `/Add` | ✅ | Add a new transaction |
| PUT | `/Edit={id}` | ✅ | Edit a transaction |
| DELETE | `/Delete` | ✅ | Delete a transaction |

### Categories — `/api/Category`

| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| GET | `/` | ✅ | Get all categories |
| GET | `/{id}` | ✅ | Get a category by ID |
| POST | `/Add` | ✅ | Add a new category |
| POST | `/Edit={id}` | ✅ | Edit a category |
| DELETE | `/Delete` | ✅ | Delete a category |

### Bills (AI Scanner) — `/api/Bills`

| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| POST | `/upload` | ✅ | Upload a receipt image (JPG, PNG, WebP) → returns structured bill data |

---

## 🏗️ Project Structure

```
├── Controllers/        # API endpoints
├── Services/           # Business logic (interfaces + implementations)
├── Repository/         # Data access layer (interfaces + implementations)
├── Model/              # EF Core entity models
├── DTO/                # Data transfer objects
├── Entity/             # DbContext
├── Cache/              # Redis cache service
├── Validators/         # FluentValidation rules
├── Custom Middleware/  # Logout blacklist middleware
```

---

## 🛠️ Tech Stack

| Technology | Purpose |
|------------|---------|
| ASP.NET Core 10 | Web API framework |
| Entity Framework Core | ORM + migrations |
| SQL Server | Primary database |
| Redis + StackExchange.Redis | Caching |
| JWT Bearer | Authentication |
| BCrypt.Net | Password hashing |
| FluentValidation | Input validation |
| Groq API (Llama 4) | AI receipt OCR |
| Swagger / OpenAPI | API documentation |

---

## 🔒 Security Notes

- Passwords are hashed with **BCrypt** — never stored in plain text
- JWT tokens expire after **15 minutes**; use the refresh token endpoint to renew
- After logout, the token is blacklisted in Redis for its remaining lifetime — it cannot be reused even if still valid
- All transaction and category endpoints are scoped to the **authenticated user** — cross-user access is blocked at the database query level

