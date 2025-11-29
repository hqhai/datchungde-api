# Clean Architecture Structure

Project đã được tổ chức lại theo mô hình **Clean Architecture** với **CQRS pattern**.

## Cấu trúc Project

```
MuaChungKhum.sln
│
├── MuaChungKhum.API/                   # Presentation Layer
│   ├── Controllers/                    # API Controllers
│   │   └── GroupsController.cs        # Example CQRS Controller
│   └── Program.cs                      # Application entry point, DI configuration
│
├── MuaChungKhum.Application/          # Application Layer (CQRS)
│   ├── Commands/                       # Command definitions
│   │   └── CreateGroupCommand.cs
│   ├── Queries/                        # Query definitions
│   │   └── GetGroupByIdQuery.cs
│   ├── Handlers/                       # Command & Query handlers
│   │   ├── CreateGroupCommandHandler.cs
│   │   └── GetGroupByIdQueryHandler.cs
│   ├── DTOs/                          # Data Transfer Objects
│   │   └── GroupDto.cs
│   └── Interfaces/                    # Repository interfaces
│       └── IGroupRepository.cs
│
├── MuaChungKhum.Domain/               # Domain Layer
│   └── Entities/                      # Domain entities
│       ├── User.cs
│       ├── Group.cs
│       ├── Session.cs
│       ├── Product.cs
│       ├── Debt.cs
│       └── ...
│
├── MuaChungKhum.Infrastructure/       # Infrastructure Layer
│   ├── Data/                          # Data access
│   │   ├── AppDbContext.cs
│   │   ├── MongoDbContext.cs
│   │   ├── DatabaseInitializer.cs
│   │   └── Migrations/
│   ├── Configuration/                 # Infrastructure configuration
│   │   └── MongoDbSettings.cs
│   └── Repositories/                  # Repository implementations
│       └── GroupRepository.cs
│
├── MuaChungKhum.Core/                 # (Legacy - to be removed)
├── MuaChungKhum.Data/                 # (Legacy - to be removed)
└── MuaChungKhum.Services/             # (Legacy - to be removed)
```

## Dependency Flow

```
API → Application → Domain
  ↓                    ↑
Infrastructure --------┘
```

- **API** references **Application** và **Infrastructure** (chỉ để DI configuration)
- **Application** references **Domain**
- **Infrastructure** references **Domain** và **Application** (để implement interfaces)
- **Domain** không reference project nào (pure business logic)

## CQRS Pattern

### Commands (Write operations)
Commands thay đổi state của hệ thống:

```csharp
// Command definition
public record CreateGroupCommand(string Name, string CreatorId) : IRequest<GroupDto>;

// Handler
public class CreateGroupCommandHandler : IRequestHandler<CreateGroupCommand, GroupDto>
{
    // Implementation
}

// Usage in Controller
[HttpPost]
public async Task<IActionResult> Create([FromBody] CreateGroupRequest request)
{
    var command = new CreateGroupCommand(request.Name, request.CreatorId);
    var result = await _mediator.Send(command);
    return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
}
```

### Queries (Read operations)
Queries đọc dữ liệu mà không thay đổi state:

```csharp
// Query definition
public record GetGroupByIdQuery(string GroupId) : IRequest<GroupDto?>;

// Handler
public class GetGroupByIdQueryHandler : IRequestHandler<GetGroupByIdQuery, GroupDto?>
{
    // Implementation
}

// Usage in Controller
[HttpGet("{id}")]
public async Task<IActionResult> GetById(string id)
{
    var query = new GetGroupByIdQuery(id);
    var result = await _mediator.Send(query);
    return result == null ? NotFound() : Ok(result);
}
```

## Thêm Feature Mới

### 1. Tạo Entity (nếu cần)
Thêm entity mới trong `MuaChungKhum.Domain/Entities/`

### 2. Tạo Repository Interface
```csharp
// MuaChungKhum.Application/Interfaces/IProductRepository.cs
public interface IProductRepository
{
    Task<Product?> GetByIdAsync(string id);
    Task<Product> CreateAsync(Product product);
    // ... other methods
}
```

### 3. Implement Repository
```csharp
// MuaChungKhum.Infrastructure/Repositories/ProductRepository.cs
public class ProductRepository : IProductRepository
{
    private readonly MongoDbContext _context;

    public ProductRepository(MongoDbContext context)
    {
        _context = context;
    }

    // Implement interface methods
}
```

### 4. Tạo Commands/Queries
```csharp
// MuaChungKhum.Application/Commands/CreateProductCommand.cs
public record CreateProductCommand(
    string Name,
    decimal Price
) : IRequest<ProductDto>;
```

### 5. Tạo Handler
```csharp
// MuaChungKhum.Application/Handlers/CreateProductCommandHandler.cs
public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, ProductDto>
{
    private readonly IProductRepository _repository;

    // Implementation
}
```

### 6. Register trong DI Container
```csharp
// MuaChungKhum.API/Program.cs
builder.Services.AddScoped<IProductRepository, ProductRepository>();
```

### 7. Tạo Controller
```csharp
// MuaChungKhum.API/Controllers/ProductsController.cs
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductCommand command)
    {
        var result = await _mediator.Send(command);
        return Ok(result);
    }
}
```

## Lợi ích của Clean Architecture + CQRS

1. **Separation of Concerns**: Mỗi layer có trách nhiệm rõ ràng
2. **Testability**: Dễ dàng test từng layer độc lập
3. **Maintainability**: Code dễ maintain và scale
4. **Flexibility**: Dễ thay đổi implementation (VD: đổi từ MongoDB sang SQL)
5. **Clear Dependencies**: Dependencies flow một chiều, dễ hiểu
6. **CQRS Benefits**:
   - Tách biệt read/write operations
   - Optimize độc lập cho reads và writes
   - Clear business operations

## Migration từ Cấu trúc Cũ

Các project legacy (Core, Data, Services) vẫn còn trong solution để backward compatibility.
Dần dần migrate code từ các project này sang:
- `Core` → `Domain`
- `Data` → `Infrastructure`
- Business logic → `Application` (CQRS)

Sau khi hoàn thành migration, có thể xóa các project cũ.

## Package Dependencies

### Domain
- Microsoft.AspNetCore.Identity.EntityFrameworkCore
- MongoDB.Driver

### Application
- MediatR
- (reference Domain)

### Infrastructure
- Microsoft.AspNetCore.Identity.EntityFrameworkCore
- Microsoft.EntityFrameworkCore.Design
- MongoDB.Driver
- Npgsql.EntityFrameworkCore.PostgreSQL
- (reference Domain, Application)

### API
- Microsoft.AspNetCore.Authentication.JwtBearer
- Swashbuckle.AspNetCore
- (reference Domain, Application, Infrastructure)
