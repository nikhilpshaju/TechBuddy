# Tech Buddy - IT Support Application

A unified IT support solution built with .NET Core 8 and Angular 17, following clean architecture principles with repository pattern and dependency injection.

## Project Structure

```
TechBuddy/
├── src/
│   ├── TechBuddy.Core/              # Domain layer (Entities & Interfaces)
│   │   ├── Entities/                 # Domain entities
│   │   └── Interfaces/               # Repository & Service interfaces
│   │
│   ├── TechBuddy.Application/        # Application layer (Business Logic & DTOs)
│   │   ├── DTOs/                     # Data Transfer Objects
│   │   └── Services/                 # Service implementations
│   │
│   ├── TechBuddy.Infrastructure/     # Infrastructure layer (Data Access)
│   │   ├── Data/                     # DbContext
│   │   └── Repositories/             # Repository implementations
│   │
│   ├── TechBuddy.API/                # Presentation layer (Web API)
│   │   ├── Controllers/              # API Controllers
│   │   ├── Program.cs                # DI Configuration
│   │   └── appsettings.json          # Configuration
│   │
│   └── TechBuddy.Web/                # Angular Frontend
│       ├── src/app/                  # Angular components
│       └── package.json              # npm dependencies
│
├── TechBuddy.sln                     # Solution file
└── README.md                         # This file
```

## Architecture Overview

### Backend (.NET Core 8)

#### 1. **Core Layer (TechBuddy.Core)**
- **Entities**: Domain models including:
  - `User` - User information and personas
  - `DeviceHealth` - Device health metrics and status
  - `DeviceIssue` - Device-specific issues
  - `Application` - Application catalog
  - `SupportTicket` - Support tickets
  - `ChatMessage` - Chat messages
  - `Recommendation` - Personalized recommendations
  - `KnowledgeArticle` - Knowledge base articles

- **Interfaces**: Repository and service contracts

#### 2. **Application Layer (TechBuddy.Application)**
- **Services**:
  - `DeviceHealthService` - Device diagnostics and recommendations
  - `ChatbotService` - LLM-powered chatbot functionality
  - `SupportService` - Ticket management
  - `RecommendationService` - Personalized content

- **DTOs**: Data transfer objects for API communication

#### 3. **Infrastructure Layer (TechBuddy.Infrastructure)**
- **DbContext**: Entity Framework Core configuration
- **Repositories**: Implementation of repository pattern with:
  - Generic `Repository<T>` base class
  - Specialized repositories for each entity
  - Unit of Work pattern implementation

#### 4. **API Layer (TechBuddy.API)**
- **Controllers**:
  - `DeviceHealthController` - Device health endpoints
  - `ChatController` - Chatbot and messaging endpoints
  - `SupportController` - Support ticket endpoints
  - `ApplicationsController` - Application catalog endpoints

### Frontend (Angular 17)
- Component-based architecture
- Routing for navigation
- SCSS for styling
- HttpClient for API integration

## Features Implemented (Based on BRD)

### ✅ Backend Features
1. **Repository Pattern**: Generic repository with Unit of Work
2. **Dependency Injection**: Proper service registration and lifecycle
3. **Entity Framework Core**: Database context and relationships
4. **RESTful API**: Controllers for all major functionalities
5. **CORS Configuration**: Enabled for Angular frontend
6. **Clean Architecture**: Separation of concerns across layers

### ✅ API Endpoints

#### Device Health
- `GET /api/DeviceHealth/user/{userId}` - Get device health by user
- `GET /api/DeviceHealth/{deviceId}/recommendations` - Get recommendations
- `POST /api/DeviceHealth/{deviceId}/diagnostics` - Run diagnostics
- `GET /api/DeviceHealth/unhealthy` - Get unhealthy devices

#### Chat
- `POST /api/Chat/message` - Send chat message
- `GET /api/Chat/history/{ticketId}` - Get chat history
- `POST /api/Chat/escalate/{ticketId}` - Escalate to live agent

#### Support
- `POST /api/Support/ticket` - Create support ticket
- `GET /api/Support/ticket/{id}` - Get ticket details
- `GET /api/Support/user/{userId}/tickets` - Get user tickets
- `POST /api/Support/ticket/{id}/callback` - Request callback
- `POST /api/Support/ticket/{id}/close` - Close ticket

#### Applications
- `GET /api/Applications` - Get all applications
- `GET /api/Applications/category/{category}` - Get by category
- `GET /api/Applications/persona/{persona}` - Get by persona
- `GET /api/Applications/popular` - Get popular applications

## Prerequisites

- .NET 8 SDK
- Node.js v20.12.1 or later
- SQL Server (LocalDB or full version)
- Visual Studio 2022 or VS Code
- Angular CLI 17

## Getting Started

### Backend Setup

1. **Navigate to the project directory**
   ```bash
   cd /project/workspace
   ```

2. **Restore NuGet packages**
   ```bash
   dotnet restore
   ```

3. **Update connection string** (if needed)
   Edit `src/TechBuddy.API/appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=TechBuddyDb;Trusted_Connection=true;MultipleActiveResultSets=true"
     }
   }
   ```

4. **Create database migrations**
   ```bash
   dotnet ef migrations add InitialCreate --project src/TechBuddy.Infrastructure --startup-project src/TechBuddy.API
   ```

5. **Update database**
   ```bash
   dotnet ef database update --project src/TechBuddy.Infrastructure --startup-project src/TechBuddy.API
   ```

6. **Build the solution**
   ```bash
   dotnet build
   ```

7. **Run the API**
   ```bash
   cd src/TechBuddy.API
   dotnet run
   ```
   
   API will be available at: `https://localhost:7xxx` or `http://localhost:5xxx`
   Swagger UI: `https://localhost:7xxx/swagger`

### Frontend Setup

1. **Navigate to Angular project**
   ```bash
   cd TechBuddy.Web
   ```

2. **Install dependencies**
   ```bash
   npm install
   ```

3. **Run development server**
   ```bash
   ng serve
   ```
   
   Application will be available at: `http://localhost:4200`

## Design Patterns Used

### 1. **Repository Pattern**
- Abstracts data access logic
- Provides a collection-like interface for domain entities
- Facilitates unit testing with mock repositories

### 2. **Unit of Work Pattern**
- Manages transactions across multiple repositories
- Ensures data consistency
- Centralizes database operations

### 3. **Dependency Injection**
- Constructor injection throughout the application
- Service lifetime management (Scoped, Transient, Singleton)
- Promotes loose coupling and testability

### 4. **Clean Architecture**
- Core: Domain entities and interfaces (no dependencies)
- Application: Business logic (depends on Core)
- Infrastructure: Data access and external services (depends on Core)
- API: Controllers and configuration (depends on all)

## Project Configuration

### Dependency Injection Setup (Program.cs)

```csharp
// DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// Repositories
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IDeviceHealthRepository, DeviceHealthRepository>();
builder.Services.AddScoped<IApplicationRepository, ApplicationRepository>();
builder.Services.AddScoped<ISupportTicketRepository, SupportTicketRepository>();
builder.Services.AddScoped<IKnowledgeArticleRepository, KnowledgeArticleRepository>();
builder.Services.AddScoped<IRecommendationRepository, RecommendationRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Services
builder.Services.AddScoped<IDeviceHealthService, DeviceHealthService>();
builder.Services.AddScoped<IChatbotService, ChatbotService>();
builder.Services.AddScoped<ISupportService, SupportService>();
builder.Services.AddScoped<IRecommendationService, RecommendationService>();

// CORS for Angular
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});
```

## Next Steps

### Frontend Development
1. Create service classes for API communication
2. Implement components based on UI screenshots:
   - Dashboard/Home component
   - Device Health component
   - Chat component
   - Support Ticket component
   - Application Catalog component
3. Add authentication and authorization
4. Implement state management (NgRx or similar)
5. Add loading indicators and error handling

### Backend Enhancements
1. Add authentication (JWT tokens)
2. Implement actual chatbot integration (LLM API)
3. Add integration with ServiceNow, Genesys
4. Implement caching (Redis)
5. Add logging (Serilog)
6. Implement rate limiting
7. Add API versioning
8. Write unit and integration tests

### Database
1. Seed initial data
2. Add indexes for performance
3. Configure Azure SQL or production database

## Technology Stack

### Backend
- **.NET 8**: Latest .NET framework
- **ASP.NET Core Web API**: RESTful API
- **Entity Framework Core 8**: ORM
- **SQL Server**: Database
- **Swagger/OpenAPI**: API documentation

### Frontend
- **Angular 17**: Frontend framework
- **TypeScript**: Type-safe JavaScript
- **SCSS**: CSS preprocessor
- **RxJS**: Reactive programming

## License

This project is developed for EY based on the Business Requirements Document (BRD).

## Contributors

- Solution Architecture: Clean Architecture with Repository Pattern
- Backend: .NET Core 8 with Entity Framework Core
- Frontend: Angular 17 with TypeScript

## Contact

For questions or support regarding this project, please refer to the BRD documentation or contact the development team.
