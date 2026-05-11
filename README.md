# Market Place

A peer-to-peer trading platform where users can list items, create trades, and make offers. Built with ASP.NET Core 9, Entity Framework Core, and SQL Server. Includes a React frontend and an optional LLM-based item value estimator.

## Features

- JWT + cookie authentication via ASP.NET Identity
- Full CRUD for items, trades, and offers
- Add items to offers; view received offers with item details
- Admin role with user management endpoints
- LLM value estimation for items (optional — requires OpenAI key)
- Serilog structured logging
- Swagger UI
- Integration test suite with Moq and WebApplicationFactory
- SQL Server via Docker; EF Core Code-First migrations

## Tech Stack

- **ASP.NET Core 9** — controller-based REST API
- **Entity Framework Core 9** — SQL Server provider, Code-First migrations
- **ASP.NET Identity** — user management and role-based auth
- **JWT Bearer** — stateless authentication
- **Serilog** — structured logging
- **AutoMapper** — DTO mapping
- **xUnit + Moq** — integration tests
- **React** (frontend, in `Frontend/`)

## Prerequisites

- .NET 9 SDK
- Docker (for SQL Server)
- Node 18+ (for the React frontend)

## Setup

### 1. Start SQL Server

```bash
docker run -e "ACCEPT_EULA=Y" -e "SA_PASSWORD=YourPassword123!" \
  -p 1433:1433 --name marketplace-sql -d mcr.microsoft.com/mssql/server:2022-latest
```

### 2. Configure environment

Create a `.env` file in `TradeHub.Api/` (or set environment variables):

```
DB_CONNECTION_STRING=Server=localhost,1433;Database=TradeHubDb;User Id=sa;Password=YourPassword123!;TrustServerCertificate=True
```

Update `TradeHub.Api/appsettings.json` with JWT settings:

```json
"JwtSettings": {
  "SecretKey": "your-secret-key-min-32-chars",
  "Issuer": "TradeHub",
  "Audience": "TradeHubClient"
}
```

### 3. Run migrations and start the API

```bash
dotnet ef database update --project TradeHub.Api
dotnet run --project TradeHub.Api
# Swagger UI at https://localhost:7xxx/swagger
```

### 4. Start the frontend

```bash
cd Frontend
npm install
npm run dev
# App at http://localhost:5173
```

## API Endpoints

### Auth
| Method | Path | Description |
|--------|------|-------------|
| POST | `/auth/login` | Log in, receive JWT |
| POST | `/auth/register/user` | Register a user account |
| POST | `/auth/register/Admin` | Register an admin (requires Admin role) |

### Items
| Method | Path | Description |
|--------|------|-------------|
| GET | `/items` | List items (pagination, filters, search) |
| GET | `/items/{id}` | Get item by ID |
| POST | `/items` | Create item |
| PUT | `/items/{id}` | Update item |
| DELETE | `/items/{id}` | Delete item |

### Trades
| Method | Path | Description |
|--------|------|-------------|
| GET | `/trades` | List all trades |
| GET | `/trades/{id}` | Get trade by ID |
| GET | `/trades/user/{userId}` | Get trades by user |
| POST | `/trades` | Create trade |
| PUT | `/trades/{id}` | Update trade |
| DELETE | `/trades/{id}` | Delete trade |

### Offers
| Method | Path | Description |
|--------|------|-------------|
| POST | `/offers` | Create offer |
| GET | `/offers/{id}` | Get offer |
| GET | `/offers/trade/{tradeId}` | All offers in a trade |
| GET | `/offers/received/{userId}` | Offers received by user |
| POST | `/offers/{id}/items` | Add item to offer |
| PUT | `/offers/{id}` | Update offer |
| DELETE | `/offers/{id}` | Delete offer |

### Admin
| Method | Path | Description |
|--------|------|-------------|
| GET | `/admin/users` | List all users |
| GET | `/admin/users/{id}` | Get user |
| POST | `/admin/users` | Create user |
| PATCH | `/admin/users/{id}` | Update user |
| DELETE | `/admin/users/{id}` | Delete user |

## Running Tests

```bash
dotnet test
```
