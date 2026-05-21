# Product API

This repository contains a .NET Web API for managing products, a React frontend client, unit and integration tests, and an architecture overview for a distributed event-driven microservices landscape.

## Projects

- `ProductApi/` - ASP.NET Core Web API with JWT authentication
- `ProductApi.Tests/` - xUnit tests for service and API integration
- `client/` - React frontend built with Vite
- `architecture.md` - Architecture diagram for a product microservice ecosystem

## Running the API

1. Open the repo in your IDE.
2. In the `/ProductApi` folder, run:
   ```bash
   dotnet run
   ```
3. The API runs (via `launchSettings.json`) on:
   - `http://localhost:5075`
   - `https://localhost:7231`
4. Swagger UI is available in development at:
   - `http://localhost:5075/swagger`
   - `https://localhost:7231/swagger`

## Running tests

From the repository root:

```bash
cd ProductApi.Tests
dotnet test
```

## Frontend setup

The frontend is located in the `client/` folder.

If you have Node.js installed:

```bash
cd client
npm install
npm run dev
```

The frontend dev server is configured to proxy API requests to `http://localhost:5075`.

## API behavior

- `GET /health` - anonymous health check endpoint
- `POST /api/auth/login` - obtain a JWT with credentials `admin` / `P@ssw0rd`
- `GET /api/products` - secure endpoint returning products, optional filters:
  - `id` (Guid)
  - `name` (contains, case-insensitive)
  - `description` (contains, case-insensitive)
  - `colour` (exact, case-insensitive)
  - `minPrice`, `maxPrice`
  - `createdAfter`, `createdBefore` (ISO 8601 recommended)
- `POST /api/products` - secure endpoint to create a new product

## Notes

This implementation uses a thread-safe in-memory repository for demonstration. In production, the repository can be replaced with a database or external persistence store.
