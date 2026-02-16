# Tech Buddy - Architecture Documentation

## System Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                     Angular Frontend                         │
│                    (TechBuddy.Web)                          │
│  ┌──────────┐  ┌──────────┐  ┌──────────┐  ┌──────────┐  │
│  │Dashboard │  │  Device  │  │   Chat   │  │  Support │  │
│  │Component │  │  Health  │  │Component │  │  Tickets │  │
│  └──────────┘  └──────────┘  └──────────┘  └──────────┘  │
│                                                             │
│  ┌──────────────────────────────────────────────────────┐  │
│  │           API Services (HTTP Client)                  │  │
│  └──────────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────────┘
                            ↓ HTTP/REST
┌─────────────────────────────────────────────────────────────┐
│                  ASP.NET Core Web API                       │
│                   (TechBuddy.API)                          │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐    │
│  │   Device     │  │    Chat      │  │   Support    │    │
│  │  Controller  │  │  Controller  │  │  Controller  │    │
│  └──────────────┘  └──────────────┘  └──────────────┘    │
│                          ↓                                  │
│  ┌─────────────────────────────────────────────────────┐  │
│  │           Dependency Injection Container             │  │
│  └─────────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│              Application Layer Services                     │
│              (TechBuddy.Application)                       │
│  ┌──────────────────┐  ┌──────────────────┐              │
│  │ DeviceHealth     │  │   Chatbot        │              │
│  │ Service          │  │   Service        │              │
│  └──────────────────┘  └──────────────────┘              │
│  ┌──────────────────┐  ┌──────────────────┐              │
│  │ Support          │  │ Recommendation   │              │
│  │ Service          │  │ Service          │              │
│  └──────────────────┘  └──────────────────┘              │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│              Infrastructure Layer                           │
│              (TechBuddy.Infrastructure)                    │
│  ┌─────────────────────────────────────────────────────┐  │
│  │              Unit of Work                            │  │
│  └─────────────────────────────────────────────────────┘  │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐   │
│  │   User       │  │ DeviceHealth │  │  Support     │   │
│  │  Repository  │  │  Repository  │  │  Repository  │   │
│  └──────────────┘  └──────────────┘  └──────────────┘   │
│                          ↓                                  │
│  ┌─────────────────────────────────────────────────────┐  │
│  │       Application DbContext (EF Core)                │  │
│  └─────────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│              SQL Server Database                            │
│                (TechBuddyDb)                               │
│  ┌─────┐  ┌─────┐  ┌─────┐  ┌─────┐  ┌─────┐           │
│  │Users│  │Device│  │Support│  │Chat │  │Apps │         │
│  │     │  │Health│  │Tickets│  │Msgs │  │     │         │
│  └─────┘  └─────┘  └─────┘  └─────┘  └─────┘           │
└─────────────────────────────────────────────────────────────┘
```

## Layer Responsibilities

### 1. Core Layer (TechBuddy.Core)
**Purpose**: Define domain entities and contracts
- **No dependencies** on other layers
- Contains domain entities (POCOs)
- Defines repository and service interfaces
- Represents the heart of the business domain

**Key Files**:
- `Entities/` - Domain models
- `Interfaces/` - Repository and service contracts

### 2. Application Layer (TechBuddy.Application)
**Purpose**: Implement business logic
- **Depends on**: Core only
- Implements service interfaces
- Contains DTOs for data transfer
- Orchestrates business workflows

**Key Components**:
- `Services/` - Business logic implementations
- `DTOs/` - Data transfer objects

### 3. Infrastructure Layer (TechBuddy.Infrastructure)
**Purpose**: Implement data access and external services
- **Depends on**: Core only
- Implements repository interfaces
- Contains EF Core DbContext
- Manages database operations

**Key Components**:
- `Data/ApplicationDbContext` - EF Core context
- `Repositories/` - Repository implementations
- `Repositories/UnitOfWork` - Transaction management

### 4. API Layer (TechBuddy.API)
**Purpose**: Expose application via REST API
- **Depends on**: All layers
- Contains controllers
- Configures dependency injection
- Handles HTTP requests/responses

**Key Components**:
- `Controllers/` - API endpoints
- `Program.cs` - DI configuration
- `appsettings.json` - Configuration

### 5. Frontend Layer (TechBuddy.Web)
**Purpose**: User interface
- **Depends on**: API layer via HTTP
- Angular 17 SPA
- Component-based architecture
- Consumes REST APIs

## Data Flow Example

### Creating a Support Ticket

```
1. User fills form in Angular
   ↓
2. Angular sends POST /api/Support/ticket
   ↓
3. SupportController receives request
   ↓
4. Controller calls ISupportService.CreateTicketAsync()
   ↓
5. SupportService validates and processes
   ↓
6. Service calls IUnitOfWork.SupportTickets.AddAsync()
   ↓
7. Repository adds entity to DbContext
   ↓
8. UnitOfWork.SaveChangesAsync() commits to database
   ↓
9. Service returns created ticket
   ↓
10. Controller returns HTTP 201 Created with ticket DTO
   ↓
11. Angular displays success message and ticket details
```

## Dependency Injection Flow

```csharp
// Program.cs - Registration
builder.Services.AddDbContext<ApplicationDbContext>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IDeviceHealthService, DeviceHealthService>();

                    ↓

// Controller - Injection
public class DeviceHealthController : ControllerBase
{
    private readonly IDeviceHealthService _service;
    
    public DeviceHealthController(IDeviceHealthService service)
    {
        _service = service;  // Injected by DI container
    }
}

                    ↓

// Service - Injection
public class DeviceHealthService : IDeviceHealthService
{
    private readonly IUnitOfWork _unitOfWork;
    
    public DeviceHealthService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;  // Injected by DI container
    }
}

                    ↓

// Unit of Work - Injection
public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private readonly IDeviceHealthRepository _deviceHealths;
    
    public UnitOfWork(
        ApplicationDbContext context,
        IDeviceHealthRepository deviceHealths)
    {
        _context = context;  // Injected by DI container
        _deviceHealths = deviceHealths;  // Injected by DI container
    }
}
```

## Repository Pattern Implementation

### Generic Repository

```csharp
public interface IRepository<T> where T : BaseEntity
{
    Task<T?> GetByIdAsync(Guid id);
    Task<IEnumerable<T>> GetAllAsync();
    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
    Task<T> AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(Guid id);
}

public class Repository<T> : IRepository<T> where T : BaseEntity
{
    protected readonly ApplicationDbContext _context;
    protected readonly DbSet<T> _dbSet;
    
    // Implementation...
}
```

### Specialized Repository

```csharp
public interface IDeviceHealthRepository : IRepository<DeviceHealth>
{
    Task<IEnumerable<DeviceHealth>> GetByUserIdAsync(Guid userId);
    Task<DeviceHealth?> GetBySerialNumberAsync(string serialNumber);
    Task<IEnumerable<DeviceHealth>> GetUnhealthyDevicesAsync();
}

public class DeviceHealthRepository : Repository<DeviceHealth>, IDeviceHealthRepository
{
    // Specialized implementations...
}
```

## Database Schema (Simplified)

```sql
Users
├── Id (PK)
├── EmployeeId (Unique)
├── Email (Unique)
├── Persona
└── IsActive

DeviceHealths
├── Id (PK)
├── UserId (FK → Users)
├── SerialNumber (Unique)
├── DexScore
├── CpuUsage
├── MemoryUsage
└── DeviceStatus

DeviceIssues
├── Id (PK)
├── DeviceHealthId (FK → DeviceHealths)
├── Title
├── Severity
└── IsResolved

SupportTickets
├── Id (PK)
├── UserId (FK → Users)
├── TicketNumber (Unique)
├── Subject
├── Status
└── Priority

ChatMessages
├── Id (PK)
├── SupportTicketId (FK → SupportTickets)
├── Message
├── IsFromBot
└── Timestamp

Applications
├── Id (PK)
├── Name
├── Category
├── Publisher
└── TargetPersonas

KnowledgeArticles
├── Id (PK)
├── Title
├── Content
├── Category
└── TargetPersonas

Recommendations
├── Id (PK)
├── Title
├── TargetPersona
├── Priority
└── IsActive
```

## CORS Configuration

```csharp
// API allows requests from Angular app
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

app.UseCors("AllowAngular");
```

## Service Lifetime Management

| Service Type | Lifetime | Reason |
|--------------|----------|---------|
| DbContext | Scoped | One instance per HTTP request |
| Repositories | Scoped | Tied to DbContext lifetime |
| Unit of Work | Scoped | Manages single transaction |
| Services | Scoped | Stateless per request |
| Controllers | Scoped | Created per request |

## Error Handling Strategy

```
Controller Level:
- Try-catch blocks
- Return appropriate HTTP status codes
- Map exceptions to error responses

Service Level:
- Validate business rules
- Throw domain-specific exceptions
- Log errors

Repository Level:
- Handle database exceptions
- Ensure data integrity
- Transaction rollback on failure
```

## Security Considerations (To Be Implemented)

1. **Authentication**: JWT tokens
2. **Authorization**: Role-based access control
3. **Input Validation**: DTOs with data annotations
4. **SQL Injection**: EF Core parameterized queries
5. **HTTPS**: Enforce SSL/TLS
6. **CORS**: Restrict origins in production

## Performance Optimization Strategies

1. **Async/Await**: All data operations are asynchronous
2. **Connection Pooling**: EF Core manages automatically
3. **Eager Loading**: Use `.Include()` for related data
4. **Caching**: To be implemented (Redis)
5. **Pagination**: To be implemented for large datasets
6. **Indexing**: Database indexes on foreign keys and unique fields

## Testing Strategy (To Be Implemented)

```
Unit Tests:
- Services with mocked repositories
- Repository methods with in-memory database
- Controllers with mocked services

Integration Tests:
- API endpoints end-to-end
- Database operations
- Authentication flow

E2E Tests:
- Angular components
- Full user workflows
```

## Deployment Architecture (Future)

```
Development:
- LocalDB/SQL Server Express
- IIS Express / Kestrel
- Angular Dev Server

Production:
- Azure SQL Database
- Azure App Service (API)
- Azure Static Web Apps (Angular)
- Application Insights (Monitoring)
- Azure Key Vault (Secrets)
```

## Design Principles Applied

1. **SOLID Principles**
   - Single Responsibility
   - Open/Closed
   - Liskov Substitution
   - Interface Segregation
   - Dependency Inversion

2. **DRY** (Don't Repeat Yourself)
   - Generic repository base class
   - Base entity for common properties

3. **Separation of Concerns**
   - Clear layer boundaries
   - Each layer has specific responsibility

4. **Dependency Inversion**
   - Depend on abstractions, not concretions
   - Interfaces define contracts

## Benefits of This Architecture

1. **Testability**: Each layer can be tested independently
2. **Maintainability**: Clear structure and separation
3. **Scalability**: Easy to add new features
4. **Flexibility**: Can swap implementations easily
5. **Reusability**: Generic patterns used throughout
6. **Team Collaboration**: Clear boundaries for parallel development

---

**Architecture Status**: ✅ Implemented and validated  
**Build Status**: ✅ Builds successfully  
**Next Steps**: Database migration → Frontend components → Integration
