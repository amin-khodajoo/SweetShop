# SweetShop

SweetShop is a full-stack solution structured with Clean Architecture on the backend (.NET 10 Web API, Entity Framework Core, SQL Server) and a modern Next.js frontend.

---

## 📁 Project Structure

```
SweetShop/
│
├── backend/
│   ├── SweetShop.API/
│   ├── SweetShop.Application/
│   ├── SweetShop.Domain/
│   ├── SweetShop.Infrastructure/
│   └── SweetShop.sln
│
├── frontend/
│   ├── src/
│   ├── public/
│   ├── package.json
│   └── next.config.ts
│
├── docker-compose.yml
├── .gitignore
└── README.md
```

---

## 🚀 Backend Overview (.NET 10 Web API)

The backend follows the **Clean Architecture** pattern:

- **`SweetShop.Domain`**: Contains the core entities (`User`, `Role`, `RefreshToken`).
- **`SweetShop.Application`**: Implements use cases (`AuthService`, `UserService`), maps entities to DTOs, and defines repository, unit-of-work, and technical service interfaces. It has no dependency on EF Core or Infrastructure.
- **`SweetShop.Infrastructure`**: Implements repositories (`UserRepository`, `RoleRepository`, `RefreshTokenRepository`) using EF Core and SQL Server, plus JWT generation and BCrypt password hashing. `SweetShopDbContext` implements `IUnitOfWork`, so repositories share one scoped context and services explicitly save changes.
- **`SweetShop.API`**: REST API endpoints, Swagger/OpenAPI setup, dependency injection configuration.

Register application use cases with `AddApplicationServices()` and infrastructure implementations with `AddInfrastructureServices(configuration)` in the API composition root. Authentication token lifetimes are bound from `JwtSettings` to `AuthTokenOptions`.

### Installed Packages

- `Microsoft.EntityFrameworkCore.SqlServer`
- `Microsoft.EntityFrameworkCore.Tools`
- `Microsoft.EntityFrameworkCore.Design`
- `Swashbuckle.AspNetCore`

### API Endpoints

- **`POST /api/auth/register`**: Register a customer and issue tokens.
- **`POST /api/auth/login`**: Sign in and issue tokens.
- **`POST /api/auth/refresh`**: Rotate a refresh token.
- **`POST /api/auth/logout`**: Revoke a refresh token.
- **`POST /api/auth/forgot-password`**: Request a password recovery OTP by phone number.
- **`POST /api/auth/reset-password`**: Set a new password using the recovery OTP.
- **`GET /api/users`**: Retrieve non-deleted users (requires the `Customer` role).
- **`GET /api/users/me`**: Retrieve the authenticated user's profile.

---

### Password recovery

Request a code with `POST /api/auth/forgot-password`:

```json
{ "phoneNumber": "09123456789" }
```

After receiving the SMS, call `POST /api/auth/reset-password`:

```json
{
  "phoneNumber": "09123456789",
  "code": "123456",
  "newPassword": "MyNewPassword123!",
  "confirmPassword": "MyNewPassword123!"
}
```

Recovery codes have six digits, expire after five minutes, and allow at most five verification attempts per issuance. Resends require a one-minute cooldown and replace the previous challenge. Only a BCrypt hash is stored. Resetting a password consumes the challenge and revokes existing refresh tokens in one database transaction. Existing JWT access tokens retain their original expiry. Passwords require 8–72 characters and at most 72 UTF-8 bytes, with matching confirmation.

Both recovery endpoints share a limit of five requests per minute per remote IP (`429` when exceeded). The cooldown and verification attempt count are stored in SQL Server; the IP limiter is local to each API process. When hosting behind a proxy, configure trusted forwarded headers so the limiter sees the client IP. A configured sender returns the same `200` response for unknown, inactive, deleted, and throttled phone numbers; invalid or expired codes receive a generic `400`, and a successful reset returns `204`. No automatic login occurs.

**SMS integration is intentionally pending.** No provider is currently selected. Implement `IPasswordResetSender` and replace the `UnavailablePasswordResetSender` registration in Infrastructure. Until then, forgot-password returns `503` for every phone number without changing recovery state. Codes are never returned by the API or logged. The adapter receives the phone number, code, expiry, and cancellation token; use `HttpRequestException` for delivery failures so the challenge is revoked and the public response stays generic. A future adapter should enqueue delivery promptly to avoid exposing account existence through SMS request latency. Provider-managed OTP verification would require adapting the verification flow as well as the sender.

`20261129130000_AddPasswordReset` is an additive migration for the four recovery columns; it has not been applied to a database. The repository already has unrelated model/snapshot drift (including the missing RefreshTokens migration and legacy User columns). This migration preserves that baseline rather than silently dropping legacy columns. Reconcile the existing schema drift against the actual database before running `dotnet ef database update`; EF's pending-model-change check will otherwise reject the update. Do not suppress that check.

Run the relational recovery checks without a real SMS service or SQL Server:

```powershell
dotnet run --project backend/SweetShop.Auth.Checks
```

The checks use an in-memory SQLite database and a test-only sender. Recovery design follows the [OWASP Forgot Password Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Forgot_Password_Cheat_Sheet.html).

## 🛠️ CLI Database Migration & Update Commands

> **Note**: Migrations and database updates have not been executed as requested. Use the following commands to add the initial migration and update your database via the CLI:

### 1. Ensure `dotnet-ef` tool is installed:
```powershell
dotnet tool install --global dotnet-ef
```
*(Or update if already installed: `dotnet tool update --global dotnet-ef`)*

### 2. Navigate to the `backend` directory:
```powershell
cd backend
```

### 3. Add the Initial Migration:
```powershell
dotnet ef migrations add InitialCreate --project SweetShop.Infrastructure --startup-project SweetShop.API
```

### 4. Apply Migration / Update the Database:
```powershell
dotnet ef database update --project SweetShop.Infrastructure --startup-project SweetShop.API
```

---

## 💻 Running the Application

### Running Backend
```powershell
cd backend/SweetShop.API
dotnet run
```
Swagger UI will be accessible at: `https://localhost:<port>/swagger`

### Running Frontend
```powershell
cd frontend
npm run dev
```
Frontend will be accessible at: `http://localhost:3000`

### Running via Docker Compose
To run SQL Server, Backend API, and Frontend concurrently:
```powershell
docker compose up --build
```
