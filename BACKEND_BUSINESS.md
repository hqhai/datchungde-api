# Mua Chung Khum - Backend Business & Configuration Documentation

## Overview

This document provides comprehensive documentation of the Mua Chung Khum backend business entities, configuration, and architecture. Mua Chung Khum is a group buying and expense splitting application with a SHIBA INU anime theme.

## Project Structure

```
backend/
├── MuaChungKhum.API/       # Minimal API endpoints (Program.cs)
├── MuaChungKhum.Core/      # Domain entities
├── MuaChungKhum.Data/      # DbContext and EF migrations
└── MuaChungKhum.Services/  # Business logic (currently empty)
```

## Business Domain Model

### Entity Relationship Overview

The application follows a hierarchical domain model:
- **User** → creates → **Group**
- **Group** → has many → **GroupMember** (join table linking User ↔ Group)
- **Group** → has many → **Session** (buying session)
- **Session** → has one → **Buyer** (User who made the purchase)
- **Session** → has many → **Product**
- **Product** → has many → **ProductShare** (amount each user owes for that product)
- **Session** → has many → **Debt** (Debtor owes Creditor)

### Core Entities

#### User Entity

**Location**: `D:\LandingPage\src\muachungkhum\backend\MuaChungKhum.Core\Entities\User.cs`

```csharp
public class User : IdentityUser<Guid>
{
    public string? DisplayName { get; set; }
    public string? Avatar { get; set; }
    public string? Provider { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public ICollection<GroupMember> GroupMemberships { get; set; } = new List<GroupMember>();
    public ICollection<Group> CreatedGroups { get; set; } = new List<Group>();
    public ICollection<Session> BuyerSessions { get; set; } = new List<Session>();
}
```

**Properties**:
- Inherits from `IdentityUser<Guid>` - provides standard Identity properties (Id, Email, UserName, PasswordHash, etc.)
- `DisplayName`: User's display name (nullable)
- `Avatar`: URL to user's avatar image (nullable)
- `Provider`: OAuth provider used for registration (nullable)
- `CreatedAt`: Account creation timestamp (UTC)

**Relationships**:
- One-to-many with `GroupMember` (user can be member of multiple groups)
- One-to-many with `Group` (user can create multiple groups)
- One-to-many with `Session` (user can be buyer in multiple sessions)

#### Group Entity

**Location**: `D:\LandingPage\src\muachungkhum\backend\MuaChungKhum.Core\Entities\Group.cs`

```csharp
public class Group
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid CreatorId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public User Creator { get; set; } = null!;
    public ICollection<GroupMember> Members { get; set; } = new List<GroupMember>();
    public ICollection<Session> Sessions { get; set; } = new List<Session>();
}
```

**Properties**:
- `Id`: Primary key (Guid)
- `Name`: Group name (required, max 200 characters)
- `CreatorId`: Foreign key to User who created the group
- `CreatedAt`: Group creation timestamp
- `UpdatedAt`: Last update timestamp (nullable)

**Relationships**:
- Many-to-one with `User` (Creator) - Restrict delete
- One-to-many with `GroupMember` (Group Members)
- One-to-many with `Session` (Buying Sessions)

#### GroupMember Entity

**Location**: `D:\LandingPage\src\muachungkhum\backend\MuaChungKhum.Core\Entities\GroupMember.cs`

```csharp
public class GroupMember
{
    public Guid Id { get; set; }
    public Guid GroupId { get; set; }
    public Guid UserId { get; set; }
    public string Role { get; set; } = "Member"; // "Admin" or "Member"
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public Group Group { get; set; } = null!;
    public User User { get; set; } = null!;
}
```

**Properties**:
- `Id`: Primary key (Guid)
- `GroupId`: Foreign key to Group
- `UserId`: Foreign key to User
- `Role`: Member role ("Admin" or "Member", defaults to "Member")
- `JoinedAt`: When user joined the group

**Relationships**:
- Many-to-one with `Group` - Cascade delete
- Many-to-one with `User` - Cascade delete
- Unique constraint on (GroupId, UserId) to prevent duplicate memberships

#### Session Entity

**Location**: `D:\LandingPage\src\muachungkhum\backend\MuaChungKhum.Core\Entities\Session.cs`

```csharp
public class Session
{
    public Guid Id { get; set; }
    public Guid GroupId { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid BuyerId { get; set; }
    public string Status { get; set; } = "Active"; // Active, Completed, Cancelled
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }

    // Navigation properties
    public Group Group { get; set; } = null!;
    public User Buyer { get; set; } = null!;
    public ICollection<Product> Products { get; set; } = new List<Product>();
    public ICollection<Debt> Debts { get; set; } = new List<Debt>();
}
```

**Properties**:
- `Id`: Primary key (Guid)
- `GroupId`: Foreign key to Group
- `Name`: Session name (required, max 200 characters)
- `BuyerId`: Foreign key to User who made the purchase
- `Status`: Session status ("Active", "Completed", "Cancelled")
- `CreatedAt`: Session creation timestamp
- `CompletedAt`: Session completion timestamp (nullable)

**Relationships**:
- Many-to-one with `Group` - Cascade delete
- Many-to-one with `User` (Buyer) - Restrict delete
- One-to-many with `Product` (Products purchased)
- One-to-many with `Debt` (Debts calculated for this session)

#### Product Entity

**Location**: `D:\LandingPage\src\muachungkhum\backend\MuaChungKhum.Core\Entities\Product.cs`

```csharp
public class Product
{
    public Guid Id { get; set; }
    public Guid SessionId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Quantity { get; set; } = 1;
    public decimal TotalPrice => Price * Quantity;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public Session Session { get; set; } = null!;
    public ICollection<ProductShare> Shares { get; set; } = new List<ProductShare>();
}
```

**Properties**:
- `Id`: Primary key (Guid)
- `SessionId`: Foreign key to Session
- `Name`: Product name (required, max 200 characters)
- `Price`: Unit price (decimal, precision 18,2)
- `Quantity`: Quantity purchased (integer, defaults to 1)
- `TotalPrice`: Calculated property (Price × Quantity)
- `CreatedAt`: Product creation timestamp

**Relationships**:
- Many-to-one with `Session` - Cascade delete
- One-to-many with `ProductShare` (How much each user owes for this product)

#### ProductShare Entity

**Location**: `D:\LandingPage\src\muachungkhum\backend\MuaChungKhum.Core\Entities\ProductShare.cs`

```csharp
public class ProductShare
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public Guid UserId { get; set; }
    public decimal ShareAmount { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public Product Product { get; set; } = null!;
    public User User { get; set; } = null!;
}
```

**Properties**:
- `Id`: Primary key (Guid)
- `ProductId`: Foreign key to Product
- `UserId`: Foreign key to User
- `ShareAmount`: Amount this user owes for the product (decimal, precision 18,2)
- `CreatedAt`: Share creation timestamp

**Relationships**:
- Many-to-one with `Product` - Cascade delete
- Many-to-one with `User` - Restrict delete

#### Debt Entity

**Location**: `D:\LandingPage\src\muachungkhum\backend\MuaChungKhum.Core\Entities\Debt.cs`

```csharp
public class Debt
{
    public Guid Id { get; set; }
    public Guid SessionId { get; set; }
    public Guid DebtorId { get; set; }
    public Guid CreditorId { get; set; }
    public decimal Amount { get; set; }
    public bool IsPaid { get; set; } = false;
    public DateTime? PaidAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public Session Session { get; set; } = null!;
    public User Debtor { get; set; } = null!;
    public User Creditor { get; set; } = null!;
}
```

**Properties**:
- `Id`: Primary key (Guid)
- `SessionId`: Foreign key to Session
- `DebtorId`: Foreign key to User who owes money
- `CreditorId`: Foreign key to User who is owed money
- `Amount`: Debt amount (decimal, precision 18,2)
- `IsPaid`: Payment status (boolean, defaults to false)
- `PaidAt`: Payment timestamp (nullable)
- `CreatedAt`: Debt creation timestamp

**Relationships**:
- Many-to-one with `Session` - Cascade delete
- Many-to-one with `User` (Debtor) - Restrict delete
- Many-to-one with `User` (Creditor) - Restrict delete

## Database Configuration

### Database Provider

**Current Configuration**: SQLite (Development)
- **Database File**: `muachungkhum.db` in API project root
- **Connection String**: `Data Source=muachungkhum.db`
- **EF Core Version**: 8.0

**Production Option**: PostgreSQL (via Docker)
- Connection string configured in appsettings.json but not actively used
- To switch: Change `UseSqlite` to `UseNpgsql` in Program.cs

### DbContext Configuration

**Location**: `D:\LandingPage\src\muachungkhum\backend\MuaChungKhum.Data\AppDbContext.cs`

```csharp
public class AppDbContext : IdentityDbContext<User, IdentityRole<Guid>, Guid>
{
    // DbSets for all entities
    public DbSet<Group> Groups => Set<Group>();
    public DbSet<GroupMember> GroupMembers => Set<GroupMember>();
    public DbSet<Session> Sessions => Set<Session>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductShare> ProductShares => Set<ProductShare>();
    public DbSet<Debt> Debts => Set<Debt>();
}
```

### Database Schema & Relationships

**Cascade Delete Behaviors**:
- **Group** → Sessions, Products: Cascade (deleting group removes all related data)
- **Session** → Products, Debts: Cascade (deleting session removes products and debts)
- **Product** → ProductShares: Cascade (deleting product removes shares)
- **User relationships**: Restrict (prevents accidental user deletion)

**Unique Constraints**:
- (GroupId, UserId) in GroupMember table (prevents duplicate memberships)

**Database Indexes**:
- Foreign key columns for performance
- Identity tables have standard ASP.NET Core Identity indexes

## Configuration Files

### appsettings.json

**Location**: `D:\LandingPage\src\muachungkhum\backend\MuaChungKhum.API\appsettings.json`

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=muachungkhum.db"
  },
  "Jwt": {
    "Key": "YourSuperSecretKeyForJwtTokenGeneration123!",
    "Issuer": "MuaChungKhum",
    "Audience": "MuaChungKhumUsers",
    "ExpiryInMinutes": 60
  },
  "Google": {
    "ClientId": "YOUR_GOOGLE_CLIENT_ID",
    "ClientSecret": "YOUR_GOOGLE_CLIENT_SECRET"
  }
}
```

#### Configuration Sections

**Logging Configuration**:
- Default log level: Information
- ASP.NET Core log level: Warning
- Configures standard Microsoft logging

**Connection Strings**:
- `DefaultConnection`: SQLite database file location
- Currently configured for SQLite development

**JWT Configuration**:
- `Key`: Secret key for JWT token signing (CHANGE IN PRODUCTION)
- `Issuer`: Token issuer identifier
- `Audience`: Expected token audience
- `ExpiryInMinutes`: Token validity period (60 minutes)

**Google OAuth Configuration**:
- `ClientId`: Google OAuth client ID
- `ClientSecret`: Google OAuth client secret
- Used for optional Google authentication

### launchSettings.json

**Location**: `D:\LandingPage\src\muachungkhum\backend\MuaChungKhum.API\Properties\launchSettings.json`

```json
{
  "profiles": {
    "MuaChungKhum.API": {
      "commandName": "Project",
      "launchBrowser": true,
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Development"
      },
      "applicationUrl": "https://localhost:5001;http://localhost:5000"
    }
  }
}
```

**Development Configuration**:
- Environment: Development
- URLs: HTTP 5000 and HTTPS 5001
- Auto-launch browser enabled

## Authentication & Authorization Configuration

### ASP.NET Core Identity Configuration

**Password Requirements** (Program.cs:49-56):
- Minimum 6 characters
- Requires at least one digit
- No uppercase/lowercase requirement
- No special character requirement
- Unique email required

**Account Settings** (Development):
- Email confirmation: Not required
- Account confirmation: Not required
- Suitable for development, should be enabled in production

### JWT Authentication Configuration

**JWT Token Generation** (Program.cs:545-567):

```csharp
static string GenerateJwtToken(User user, IConfiguration configuration)
{
    // Claims included in token:
    // - "sub": User ID (Guid)
    // - "email": User email
    // - "name": User display name

    // Token expires after configured minutes (default: 60)
    // Signed with HS256 algorithm using secret key
}
```

**JWT Claims Structure**:
- `sub`: User ID (Guid) - Primary identifier
- `email`: User email address
- `name`: User display name

**Token Validation Parameters**:
- Validate issuer signing key: true
- Validate issuer: true
- Validate audience: true
- Validate lifetime: true
- Clock skew: TimeSpan.Zero (strict time validation)

### Google OAuth Configuration

**Enabled Providers**:
- JWT Bearer authentication (primary)
- Google OAuth (optional for social login)

**Configuration Requirements**:
- Google Client ID and Secret in appsettings.json
- Properly configured Google OAuth consent screen

## CORS Policy Configuration

**Current Policy**: "AllowAll" (Development)

```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});
```

**Development Configuration**:
- Allows any origin
- Allows any HTTP method
- Allows any headers
- Should be restricted in production for security

## API Architecture

### Minimal API Pattern

**All endpoints defined in**: `D:\LandingPage\src\muachungkhum\backend\MuaChungKhum.API\Program.cs`

**Key Endpoints**:
- Health check: `GET /`
- Authentication: `POST /api/auth/register`, `POST /api/auth/login`
- Groups: `GET /api/groups`, `POST /api/groups`, `GET /api/groups/{id}`
- Sessions: `GET /api/sessions`, `POST /api/sessions`, `GET /api/sessions/{id}`
- Products: `POST /api/products`, `PUT /api/products/{id}`, `DELETE /api/products/{id}`
- Product Shares: `POST /api/products/{productId}/shares`, `DELETE /api/products/{productId}/shares/{shareId}`
- Debts: `POST /api/sessions/{sessionId}/calculate-debts`, `PUT /api/debts/{debtId}/mark-paid`, `GET /api/users/{userId}/debts`

### Authorization

**Protected Endpoints**: All endpoints except:
- `POST /api/auth/register`
- `POST /api/auth/login`
- `GET /` (health check)

**User Context Access**:
```csharp
var userId = Guid.Parse(context.User.FindFirst("sub")?.Value ?? "");
```

## Business Logic

### Debt Calculation Algorithm

**Location**: Program.cs:429-497

**Process**:
1. Clear existing debts for the session
2. Iterate through all products and their shares
3. Calculate total amount each user owes
4. Create debt records where each user owes the buyer
5. Skip creating debt for buyer themselves

**Key Logic**:
- Only users who have shares accumulate debt
- Buyer (creditor) doesn't owe themselves
- All debts flow from debtors to single buyer per session

### User Registration Flow

**Auto-confirmation** (Development):
1. User creation with email as username
2. Auto-generate and apply email confirmation token
3. Skip email verification for development convenience

## Dependencies

### NuGet Packages (MuaChungKhum.API.csproj)

**Core Framework**:
- `Microsoft.AspNetCore.OpenApi` 8.0.0
- `Swashbuckle.AspNetCore` 6.5.0 (Swagger)

**Database & Identity**:
- `Microsoft.EntityFrameworkCore.Tools` 8.0.0
- `Microsoft.AspNetCore.Identity.EntityFrameworkCore` 8.0.0

**Authentication**:
- `Microsoft.AspNetCore.Authentication.JwtBearer` 8.0.0
- `Microsoft.AspNetCore.Authentication.Google` 8.0.0

### Project References

- `MuaChungKhum.Core` (Domain entities)
- `MuaChungKhum.Data` (DbContext & migrations)
- `MuaChungKhum.Services` (Business logic - currently empty)

## Development Considerations

### Production Security Recommendations

1. **Change JWT Secret Key**: Replace default key with cryptographically secure secret
2. **Enable HTTPS Only**: Remove `RequireHttpsMetadata = false`
3. **Restrict CORS**: Limit to specific frontend domains
4. **Enable Email Confirmation**: Required for production security
5. **Use PostgreSQL**: Switch from SQLite for production scalability
6. **Environment Variables**: Store sensitive config in environment variables
7. **Logging**: Configure appropriate logging levels and log retention
8. **Rate Limiting**: Implement API rate limiting
9. **Input Validation**: Add comprehensive validation for all DTOs

### Database Migration Notes

- **Current Migration**: `20251113164750_InitialCreate`
- **Database Provider**: SQLite (development)
- **Migration Command**: `dotnet ef migrations add MigrationName --project ../MuaChungKhum.Data`
- **Update Command**: `dotnet ef database update --project ../MuaChungKhum.Data`

This documentation provides a complete overview of the backend business entities, configuration, and architectural patterns used in the Mua Chung Khum application.