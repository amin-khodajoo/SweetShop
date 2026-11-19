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

- **`SweetShop.Domain`**: Contains the core business entities (`Person` entity with `FirstName` and `LastName`).
- **`SweetShop.Application`**: Defines interfaces and business logic (`IPersonRepository`, `IPersonService`, `PersonService`).
- **`SweetShop.Infrastructure`**: Implements EF Core data access (`SweetShopDbContext`, `PersonRepository`, SQL Server provider).
- **`SweetShop.API`**: REST API endpoints, Swagger/OpenAPI setup, dependency injection configuration.

### Installed Packages

- `Microsoft.EntityFrameworkCore.SqlServer`
- `Microsoft.EntityFrameworkCore.Tools`
- `Microsoft.EntityFrameworkCore.Design`
- `Swashbuckle.AspNetCore`

### API Endpoints

- **`GET /api/Persons`**: Retrieve all person records.
- **`GET /api/Persons/{id}`**: Retrieve a specific person record by ID.

---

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
