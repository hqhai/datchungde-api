# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Build and Run Commands

```bash
# Build the solution
dotnet build MuaChungKhum.sln

# Run the API (from backend directory)
dotnet run --project MuaChungKhum.API

# Run with hot reload for development
dotnet watch --project MuaChungKhum.API

# Clean and rebuild
dotnet clean && dotnet build
```

### Database Management

```bash
# Start MongoDB via Docker
docker-compose up -d mongodb

# Start MongoDB with web UI (Mongo Express at http://localhost:8081)
docker-compose up -d mongodb mongo-express

# Run database migration tool (reset/seed/check status)
dotnet run --project MuaChungKhum.Tools
```

### API Endpoints
- **HTTP**: http://localhost:5110
- **HTTPS**: https://localhost:7102
- **Swagger UI**: http://localhost:5110/swagger
- **MongoDB**: mongodb://localhost:27017 (database: `muachungkhum`)

## Architecture

This is a .NET 9 backend for a group buying and expense splitting application, following **Clean Architecture** with **CQRS pattern** using MediatR.

### Project Structure

```
MuaChungKhum.sln
├── MuaChungKhum.API/           # Presentation layer (Controllers, Program.cs)
├── MuaChungKhum.Application/   # CQRS layer (Commands, Queries, Handlers, DTOs, Interfaces)
├── MuaChungKhum.Domain/        # Domain entities (pure business logic, no dependencies)
├── MuaChungKhum.Infrastructure/# Data access (MongoDB, Repositories, EF migrations)
└── MuaChungKhum.Tools/         # Database migration CLI tool
```

### Dependency Flow

```
API → Application → Domain
  ↓                    ↑
Infrastructure --------┘
```

- **Domain** has no dependencies (pure entities)
- **Application** references Domain (contains CQRS commands/queries/handlers and repository interfaces)
- **Infrastructure** references Domain + Application (implements repository interfaces)
- **API** references all layers (DI configuration)

### CQRS Pattern

Commands (write) and Queries (read) are handled via MediatR:

```csharp
// Command definition (Application/Commands/)
public record CreateGroupCommand(string Name, string CreatorId) : IRequest<GroupDto>;

// Handler (Application/Handlers/)
public class CreateGroupCommandHandler : IRequestHandler<CreateGroupCommand, GroupDto> { }

// Controller usage
var result = await _mediator.Send(new CreateGroupCommand(name, creatorId));
```

### Domain Model

Core entities: `User`, `Group`, `GroupMember`, `Session`, `Product`, `ProductShare`, `Debt`

Relationships:
- User creates Groups
- Group has GroupMembers (join table)
- Group has Sessions (buying sessions)
- Session has Products and Debts
- Product has ProductShares (amount each user owes)

### Adding New Features

1. Create Entity in `Domain/Entities/`
2. Create Repository Interface in `Application/Interfaces/`
3. Implement Repository in `Infrastructure/Repositories/`
4. Create Commands/Queries in `Application/Commands/` or `Application/Queries/`
5. Create Handlers in `Application/Handlers/`
6. Register DI in `API/Program.cs`
7. Create Controller in `API/Controllers/`

### Key Technologies

- .NET 9, MongoDB (primary database), MediatR (CQRS)
- JWT + Google OAuth authentication
- ASP.NET Core Identity with MongoDB storage
