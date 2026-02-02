# Meeting Room Booking System API - Architecture & Structure

## Technology Stack
- **Framework**: .NET 9
- **Language**: C# 13
- **Architecture**: Clean Architecture with Domain-Driven Design (DDD)
- **API Style**: RESTful API

## Core Architectural Principles
1. **Separation of Concerns**: Each module has a single, well-defined responsibility
2. **Dependency Inversion**: High-level modules don't depend on low-level modules; both depend on abstractions
3. **SOLID Principles**: Single Responsibility, Open-Closed, Liskov Substitution, Interface Segregation, Dependency Inversion
4. **DRY (Don't Repeat Yourself)**: Reusable components and shared abstractions
5. **Minimal Coupling**: Modules communicate through well-defined interfaces
6. **Testability**: Each module can be tested independently

---

## Module Structure

### 1. **Domain Module** (`Collectia.AIDD.Domain`)
**Purpose**: Contains the core business logic and domain entities. No dependencies on other modules.

**Responsibilities**:
- Define domain entities (aggregates, entities, value objects)
- Business rules and domain logic
- Domain events
- Domain exceptions

**Key Components**:
```
Domain/
├── Entities/
│   ├── MeetingRoom.cs          # Room aggregate root
│   ├── Booking.cs               # Booking aggregate root
│   ├── User.cs                  # User aggregate root
│   └── TimeSlot.cs              # Value object
├── ValueObjects/
│   ├── BookingStatus.cs         # Enum: Pending, Confirmed, Cancelled
│   ├── RoomCapacity.cs          # Value object with validation
│   ├── BookingPeriod.cs         # Start/End time with validation
│   └── RoomAmenities.cs         # Projector, Whiteboard, etc.
├── Events/
│   ├── BookingCreatedEvent.cs
│   ├── BookingCancelledEvent.cs
│   └── RoomAvailabilityChangedEvent.cs
├── Exceptions/
│   ├── BookingConflictException.cs
│   ├── RoomNotAvailableException.cs
│   └── InvalidBookingPeriodException.cs
└── Interfaces/
    └── IDomainEvent.cs
```

**Dependencies**: None (pure domain logic)

---

### 2. **Application Module** (`Collectia.AIDD.Application`)
**Purpose**: Orchestrates business workflows and use cases. Depends only on Domain module.

**Responsibilities**:
- Define application use cases (commands and queries)
- Application services and orchestration
- DTOs for data transfer
- Validation logic
- Interface definitions for infrastructure concerns

**Key Components**:
```
Application/
├── UseCases/
│   ├── Bookings/
│   │   ├── Commands/
│   │   │   ├── CreateBookingCommand.cs
│   │   │   ├── CreateBookingCommandHandler.cs
│   │   │   ├── CancelBookingCommand.cs
│   │   │   ├── CancelBookingCommandHandler.cs
│   │   │   ├── UpdateBookingCommand.cs
│   │   │   └── UpdateBookingCommandHandler.cs
│   │   └── Queries/
│   │       ├── GetBookingByIdQuery.cs
│   │       ├── GetBookingByIdQueryHandler.cs
│   │       ├── GetUserBookingsQuery.cs
│   │       └── GetAvailableRoomsQuery.cs
│   ├── Rooms/
│   │   ├── Commands/
│   │   │   ├── CreateRoomCommand.cs
│   │   │   ├── UpdateRoomCommand.cs
│   │   │   └── DeleteRoomCommand.cs
│   │   └── Queries/
│   │       ├── GetAllRoomsQuery.cs
│   │       ├── GetRoomByIdQuery.cs
│   │       └── SearchRoomsQuery.cs
│   └── Users/
│       ├── Commands/
│       │   ├── RegisterUserCommand.cs
│       │   └── UpdateUserProfileCommand.cs
│       └── Queries/
│           └── GetUserProfileQuery.cs
├── DTOs/
│   ├── BookingDto.cs
│   ├── RoomDto.cs
│   ├── UserDto.cs
│   └── AvailabilityDto.cs
├── Validators/
│   ├── CreateBookingValidator.cs
│   ├── CreateRoomValidator.cs
│   └── BookingPeriodValidator.cs
├── Interfaces/
│   ├── Repositories/
│   │   ├── IBookingRepository.cs
│   │   ├── IRoomRepository.cs
│   │   └── IUserRepository.cs
│   ├── Services/
│   │   ├── INotificationService.cs
│   │   ├── IEmailService.cs
│   │   └── IAvailabilityService.cs
│   └── Infrastructure/
│       ├── IUnitOfWork.cs
│       └── IDateTime.cs
├── Mappings/
│   └── MappingProfile.cs          # AutoMapper profiles
└── Common/
    ├── Result.cs                  # Result pattern for error handling
    └── ValidationException.cs
```

**Dependencies**: 
- Domain module only

---

### 3. **Infrastructure Module** (`Collectia.AIDD.Infrastructure`)
**Purpose**: Implements infrastructure concerns and external dependencies.

**Responsibilities**:
- Database access (EF Core)
- External service integrations
- File system access
- Caching
- Email/SMS services
- Implementation of Application interfaces

**Key Components**:
```
Infrastructure/
├── Persistence/
│   ├── ApplicationDbContext.cs
│   ├── Configurations/
│   │   ├── BookingConfiguration.cs    # EF Core entity configuration
│   │   ├── RoomConfiguration.cs
│   │   └── UserConfiguration.cs
│   ├── Repositories/
│   │   ├── BookingRepository.cs
│   │   ├── RoomRepository.cs
│   │   └── UserRepository.cs
│   ├── UnitOfWork.cs
│   └── Migrations/
├── Services/
│   ├── EmailService.cs
│   ├── NotificationService.cs
│   ├── AvailabilityService.cs
│   └── DateTimeService.cs
├── Caching/
│   ├── RedisCacheService.cs
│   └── ICacheService.cs
└── ExternalServices/
    ├── CalendarIntegrationService.cs  # Outlook/Google Calendar
    └── ICalendarService.cs
```

**Dependencies**: 
- Application module (implements interfaces)
- Domain module (for entities)
- External packages (EF Core, etc.)

---

### 4. **API Module** (`Collectia.AIDD.Api`)
**Purpose**: RESTful API endpoints and HTTP concerns.

**Responsibilities**:
- HTTP endpoints (controllers)
- API versioning
- Request/response handling
- Authentication/Authorization
- Swagger/OpenAPI documentation
- Middleware (logging, exception handling)
- Dependency injection configuration

**Key Components**:
```
Api/
├── Controllers/
│   ├── V1/
│   │   ├── BookingsController.cs
│   │   ├── RoomsController.cs
│   │   └── UsersController.cs
│   └── V2/
│       └── BookingsController.cs      # API versioning example
├── Middleware/
│   ├── ExceptionHandlingMiddleware.cs
│   ├── RequestLoggingMiddleware.cs
│   └── PerformanceMiddleware.cs
├── Filters/
│   ├── ValidationFilter.cs
│   └── AuthorizationFilter.cs
├── Extensions/
│   ├── ServiceCollectionExtensions.cs # DI registration
│   └── ApplicationBuilderExtensions.cs
├── Configuration/
│   ├── SwaggerConfiguration.cs
│   └── AuthenticationConfiguration.cs
└── Program.cs                         # Application entry point
```

**Dependencies**: 
- Application module (use cases)
- Infrastructure module (DI registration)

**API Endpoints Structure**:
```
/api/v1/rooms
  GET    /                  # Get all rooms
  GET    /{id}              # Get room by ID
  POST   /                  # Create new room
  PUT    /{id}              # Update room
  DELETE /{id}              # Delete room
  GET    /search            # Search rooms with filters
  GET    /{id}/availability # Check room availability

/api/v1/bookings
  GET    /                  # Get all bookings (admin)
  GET    /{id}              # Get booking by ID
  POST   /                  # Create new booking
  PUT    /{id}              # Update booking
  DELETE /{id}              # Cancel booking
  GET    /my-bookings       # Get current user's bookings
  GET    /available-slots   # Get available time slots

/api/v1/users
  GET    /me                # Get current user profile
  PUT    /me                # Update current user profile
  GET    /{id}/bookings     # Get user's bookings (admin)
```

---

### 5. **Shared/Common Module** (`Collectia.AIDD.Shared`)
**Purpose**: Cross-cutting concerns and utilities shared across modules.

**Responsibilities**:
- Common constants
- Extension methods
- Utility classes
- Shared abstractions

**Key Components**:
```
Shared/
├── Constants/
│   ├── ErrorCodes.cs
│   ├── CacheKeys.cs
│   └── AppSettings.cs
├── Extensions/
│   ├── DateTimeExtensions.cs
│   ├── StringExtensions.cs
│   └── EnumerableExtensions.cs
├── Helpers/
│   └── TimeSlotHelper.cs
└── Abstractions/
    └── IDateTimeProvider.cs
```

**Dependencies**: None or minimal

---

### 6. **Contracts Module** (`Collectia.AIDD.Contracts`)
**Purpose**: API contracts and request/response models.

**Responsibilities**:
- Request models
- Response models
- API contracts
- Client-facing DTOs

**Key Components**:
```
Contracts/
├── Requests/
│   ├── Bookings/
│   │   ├── CreateBookingRequest.cs
│   │   ├── UpdateBookingRequest.cs
│   │   └── SearchBookingsRequest.cs
│   └── Rooms/
│       ├── CreateRoomRequest.cs
│       └── UpdateRoomRequest.cs
└── Responses/
    ├── Bookings/
    │   ├── BookingResponse.cs
    │   └── BookingListResponse.cs
    ├── Rooms/
    │   ├── RoomResponse.cs
    │   └── AvailabilityResponse.cs
    └── Common/
        ├── ApiResponse.cs
        ├── PagedResponse.cs
        └── ErrorResponse.cs
```

**Dependencies**: None

---

### 7. **Tests Modules**

#### 7.1 **Unit Tests** (`Collectia.AIDD.UnitTests`)
```
UnitTests/
├── Domain/
│   ├── Entities/
│   │   ├── BookingTests.cs
│   │   └── MeetingRoomTests.cs
│   └── ValueObjects/
│       └── BookingPeriodTests.cs
├── Application/
│   ├── UseCases/
│   │   ├── CreateBookingCommandHandlerTests.cs
│   │   └── GetAvailableRoomsQueryHandlerTests.cs
│   └── Validators/
│       └── CreateBookingValidatorTests.cs
└── Infrastructure/
    └── Repositories/
        └── BookingRepositoryTests.cs
```

#### 7.2 **Integration Tests** (`Collectia.AIDD.IntegrationTests`)
```
IntegrationTests/
├── Api/
│   ├── BookingsControllerTests.cs
│   └── RoomsControllerTests.cs
├── Infrastructure/
│   └── DatabaseTests.cs
└── TestHelpers/
    ├── WebApplicationFactoryHelper.cs
    └── DatabaseSeeder.cs
```

---

## Key Design Patterns

### 1. **CQRS (Command Query Responsibility Segregation)**
- Separate read and write operations
- Commands modify state, Queries retrieve data
- Use MediatR for command/query handling

### 2. **Repository Pattern**
- Abstract data access logic
- Interfaces in Application, implementation in Infrastructure
- Unit of Work for transaction management

### 3. **Result Pattern**
- Return Result<T> instead of throwing exceptions for business logic failures
- Explicit error handling
- Better flow control

### 4. **Specification Pattern**
- Complex query logic encapsulated in reusable specifications
- Compose filtering logic
- Example: `RoomAvailabilitySpecification`

### 5. **Domain Events**
- Decouple side effects from business logic
- Async event handlers for notifications
- Example: When booking is created, send email notification

### 6. **Dependency Injection**
- Constructor injection throughout
- Interface-based dependencies
- Lifecycle management (Singleton, Scoped, Transient)

---

## Module Dependencies Flow

```
API → Application → Domain
 ↓         ↓
Infrastructure
 ↓
Shared/Contracts (used by all)
```

**Dependency Rules**:
1. Domain has zero dependencies on other modules
2. Application depends only on Domain
3. Infrastructure depends on Application and Domain
4. API depends on Application and Infrastructure (for DI)
5. All modules can reference Shared/Contracts

---

## Data Flow Example: Create Booking

1. **API Layer**: `BookingsController` receives `CreateBookingRequest`
2. **API Layer**: Maps request to `CreateBookingCommand`
3. **API Layer**: Sends command via MediatR
4. **Application Layer**: `CreateBookingCommandHandler` receives command
5. **Application Layer**: Validates business rules
6. **Application Layer**: Calls `IBookingRepository` to check availability
7. **Domain Layer**: `Booking` entity enforces invariants
8. **Application Layer**: Calls repository to save
9. **Infrastructure Layer**: `BookingRepository` persists to database via EF Core
10. **Application Layer**: Publishes `BookingCreatedEvent`
11. **Application Layer**: Event handler triggers notification
12. **Infrastructure Layer**: `EmailService` sends confirmation email
13. **Application Layer**: Returns `Result<BookingDto>`
14. **API Layer**: Maps to `BookingResponse` and returns HTTP 201

---

## Configuration & Best Practices

### Authentication & Authorization
- Use JWT tokens for authentication
- Role-based authorization (Admin, User, Manager)
- Claim-based policies for fine-grained control

### Validation Strategy
- FluentValidation for input validation
- Domain validation for business rules
- Fail-fast validation in API layer

### Error Handling
- Global exception handling middleware
- Consistent error response format
- Appropriate HTTP status codes
- Detailed logging without exposing sensitive data

### Database Strategy
- EF Core with Code-First approach
- Database migrations for version control
- Repository pattern for data access
- Use AsNoTracking() for read-only queries

### Performance Considerations
- Caching for frequently accessed data (rooms, availability)
- Async/await throughout
- Database indexing on commonly queried fields
- Pagination for list endpoints

### Logging & Monitoring
- Serilog for structured logging
- Application Insights for monitoring
- Log levels: Trace, Debug, Information, Warning, Error, Critical
- Correlation IDs for request tracking

### Security
- Input validation and sanitization
- SQL injection prevention (EF Core parameterized queries)
- CORS configuration
- Rate limiting
- API key for external service access

---

## Example Domain Entity: Booking

```csharp
public class Booking
{
    public Guid Id { get; private set; }
    public Guid RoomId { get; private set; }
    public Guid UserId { get; private set; }
    public BookingPeriod Period { get; private set; }
    public BookingStatus Status { get; private set; }
    public string Purpose { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private readonly List<IDomainEvent> _domainEvents = new();
    public IReadOnlyList<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    private Booking() { } // EF Core

    public static Result<Booking> Create(
        Guid roomId,
        Guid userId,
        BookingPeriod period,
        string purpose)
    {
        // Validation logic
        if (period.Start < DateTime.UtcNow)
            return Result<Booking>.Failure("Cannot book in the past");

        var booking = new Booking
        {
            Id = Guid.NewGuid(),
            RoomId = roomId,
            UserId = userId,
            Period = period,
            Status = BookingStatus.Pending,
            Purpose = purpose,
            CreatedAt = DateTime.UtcNow
        };

        booking._domainEvents.Add(new BookingCreatedEvent(booking.Id));
        return Result<Booking>.Success(booking);
    }

    public Result Cancel()
    {
        if (Status == BookingStatus.Cancelled)
            return Result.Failure("Booking already cancelled");

        if (Period.Start < DateTime.UtcNow)
            return Result.Failure("Cannot cancel past bookings");

        Status = BookingStatus.Cancelled;
        UpdatedAt = DateTime.UtcNow;
        _domainEvents.Add(new BookingCancelledEvent(Id));

        return Result.Success();
    }
}
```

---

## Development Workflow

1. **Start with Domain**: Define entities, value objects, and business rules
2. **Define Application Use Cases**: Create commands/queries and handlers
3. **Implement Infrastructure**: Set up database, repositories, external services
4. **Build API Endpoints**: Create controllers and map requests/responses
5. **Write Tests**: Unit tests for domain/application, integration tests for API
6. **Documentation**: Swagger/OpenAPI for API documentation
7. **Deployment**: Containerize with Docker, deploy to Azure/AWS

---

## Project File Structure Summary

```
Solution: Collectia.AIDD
├── src/
│   ├── Collectia.AIDD.Domain/
│   ├── Collectia.AIDD.Application/
│   ├── Collectia.AIDD.Infrastructure/
│   ├── Collectia.AIDD.Api/
│   ├── Collectia.AIDD.Shared/
│   └── Collectia.AIDD.Contracts/
├── tests/
│   ├── Collectia.AIDD.UnitTests/
│   └── Collectia.AIDD.IntegrationTests/
├── docs/
│   ├── API.md
│   ├── Architecture.md
│   └── Setup.md
└── README.md
```

---

## NuGet Packages by Module

### Domain
- No external packages (pure C#)

### Application
- MediatR (CQRS pattern)
- FluentValidation
- AutoMapper

### Infrastructure
- Microsoft.EntityFrameworkCore
- Microsoft.EntityFrameworkCore.SqlServer
- StackExchange.Redis (caching)
- SendGrid or MailKit (email)
- Dapper (if needed for complex queries)

### API
- Microsoft.AspNetCore.Authentication.JwtBearer
- Swashbuckle.AspNetCore (Swagger)
- Serilog.AspNetCore
- AspNetCore.HealthChecks

### Tests
- xUnit or NUnit
- Moq or NSubstitute
- FluentAssertions
- Microsoft.AspNetCore.Mvc.Testing (integration tests)

---

## Summary

This architecture ensures:
- **Loose Coupling**: Modules communicate through interfaces
- **High Cohesion**: Each module has a clear, focused purpose
- **Testability**: Each layer can be tested independently
- **Maintainability**: Changes in one module have minimal impact on others
- **Scalability**: Easy to add new features or replace implementations
- **Clean Code**: Follows SOLID principles and best practices

Follow this structure to build a robust, maintainable, and scalable meeting room booking system API.
