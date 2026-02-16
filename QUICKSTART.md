# Tech Buddy - Quick Start Guide

## Overview
This guide will help you get the Tech Buddy application up and running quickly.

## What's Been Created

### ✅ Backend (.NET Core 8)
- **4 Projects** following Clean Architecture:
  - `TechBuddy.Core` - Domain entities and interfaces
  - `TechBuddy.Application` - Business logic and services
  - `TechBuddy.Infrastructure` - Data access with EF Core
  - `TechBuddy.API` - RESTful API controllers

- **Key Features**:
  - Repository Pattern with Unit of Work
  - Dependency Injection configured
  - 9 Domain Entities (User, DeviceHealth, SupportTicket, etc.)
  - 4 API Controllers with multiple endpoints
  - CORS enabled for Angular
  - Swagger documentation

### ✅ Frontend (Angular 17)
- Angular project with routing and SCSS support
- Ready for component development

## Quick Commands

### Build and Run Backend

```bash
# From workspace root
export HOME=/root
cd /project/workspace

# Build entire solution
dotnet build

# Run API
cd src/TechBuddy.API
dotnet run

# Access Swagger UI
# Open browser: https://localhost:<port>/swagger
```

### Run Frontend

```bash
# From workspace root
cd TechBuddy.Web

# Install dependencies (if not done)
npm install

# Start development server
ng serve

# Access app
# Open browser: http://localhost:4200
```

## Project Structure at a Glance

```
TechBuddy/
├── src/
│   ├── TechBuddy.Core/           # ✅ Domain entities & interfaces
│   ├── TechBuddy.Application/    # ✅ Services & DTOs
│   ├── TechBuddy.Infrastructure/ # ✅ Repositories & DbContext
│   └── TechBuddy.API/            # ✅ Controllers & DI setup
├── TechBuddy.Web/                # ✅ Angular 17 project
└── TechBuddy.sln                 # ✅ Solution file
```

## API Endpoints Available

| Endpoint | Method | Description |
|----------|--------|-------------|
| `/api/DeviceHealth/user/{userId}` | GET | Get device health |
| `/api/DeviceHealth/{id}/recommendations` | GET | Get recommendations |
| `/api/DeviceHealth/{id}/diagnostics` | POST | Run diagnostics |
| `/api/Chat/message` | POST | Send chat message |
| `/api/Chat/history/{ticketId}` | GET | Get chat history |
| `/api/Support/ticket` | POST | Create support ticket |
| `/api/Support/ticket/{id}` | GET | Get ticket details |
| `/api/Applications` | GET | Get all applications |
| `/api/Applications/category/{category}` | GET | Get apps by category |

## Database Setup (Required)

Before running the API, you need to create the database:

```bash
# Install EF Core tools (if not installed)
dotnet tool install --global dotnet-ef

# Create migration
cd /project/workspace
dotnet ef migrations add InitialCreate \
  --project src/TechBuddy.Infrastructure \
  --startup-project src/TechBuddy.API

# Update database
dotnet ef database update \
  --project src/TechBuddy.Infrastructure \
  --startup-project src/TechBuddy.API
```

## Architecture Patterns Implemented

### 1. Repository Pattern
```csharp
// Example usage
public class DeviceHealthService
{
    private readonly IUnitOfWork _unitOfWork;
    
    public DeviceHealthService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
    
    public async Task<DeviceHealth> GetDeviceAsync(Guid userId)
    {
        var devices = await _unitOfWork.DeviceHealths
            .GetByUserIdAsync(userId);
        return devices.FirstOrDefault();
    }
}
```

### 2. Dependency Injection
All services and repositories are registered in `Program.cs` with appropriate lifetimes (Scoped).

### 3. Clean Architecture
- **Core**: No dependencies on other layers
- **Application**: Depends only on Core
- **Infrastructure**: Implements Core interfaces
- **API**: Orchestrates all layers

## What's Next?

### Phase 1: Complete Backend Integration
1. Set up database and run migrations
2. Test API endpoints using Swagger
3. Add seed data for testing

### Phase 2: Frontend Development
1. Create API service classes in Angular
2. Develop components based on UI mockups:
   - Dashboard/Home
   - Device Health Status
   - Chat Interface
   - Support Tickets
   - Application Catalog
3. Add routing between components

### Phase 3: Integration & Features
1. Connect Angular to API
2. Add authentication (JWT)
3. Implement real-time chat (SignalR)
4. Add LLM integration for chatbot
5. Integrate with external systems (ServiceNow, Genesys)

## Key Files to Review

### Backend
- `src/TechBuddy.Core/Entities/` - Domain models
- `src/TechBuddy.Core/Interfaces/` - Repository & service interfaces
- `src/TechBuddy.Infrastructure/Repositories/` - Repository implementations
- `src/TechBuddy.Application/Services/` - Business logic
- `src/TechBuddy.API/Controllers/` - API endpoints
- `src/TechBuddy.API/Program.cs` - DI configuration

### Frontend
- `TechBuddy.Web/src/app/` - Angular components
- `TechBuddy.Web/angular.json` - Angular configuration

## Troubleshooting

### Build Errors
```bash
# Clean and rebuild
dotnet clean
dotnet build
```

### Database Connection Issues
Check `appsettings.json` connection string:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=TechBuddyDb;Trusted_Connection=true;MultipleActiveResultSets=true"
}
```

### Angular Port Conflicts
```bash
# Use different port
ng serve --port 4201
```

## Technology Highlights

- **Backend**: .NET 8, EF Core 8, SQL Server
- **Frontend**: Angular 17, TypeScript, SCSS
- **Patterns**: Repository, Unit of Work, Dependency Injection, Clean Architecture
- **API**: RESTful with Swagger documentation

## Testing the Setup

1. **Build Backend**: `dotnet build` (should succeed with 1 warning)
2. **Run API**: `dotnet run` in `src/TechBuddy.API`
3. **Access Swagger**: Navigate to the Swagger URL shown in console
4. **Test Endpoints**: Use Swagger UI to test API endpoints

## Support

Refer to:
- `README.md` for detailed documentation
- BRD (Business Requirements Document) for features
- UI screenshots for design reference

---

**Status**: ✅ Backend architecture complete and building successfully  
**Next**: Database setup → Frontend components → Integration
