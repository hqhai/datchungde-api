using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using MuaChungKhum.Domain.Entities;
using MuaChungKhum.Infrastructure.Data;
using MuaChungKhum.Infrastructure.Configuration;
using MuaChungKhum.Infrastructure.Repositories;
using MuaChungKhum.Application.Interfaces;
using MongoDB.Driver;
using MongoDB.Bson;

// Clear default JWT claim mappings to preserve original claim names (e.g., "sub" instead of ClaimTypes.NameIdentifier)
JwtSecurityTokenHandler.DefaultInboundClaimTypeMap.Clear();

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Configure MongoDB
builder.Services.Configure<MongoDbSettings>(builder.Configuration.GetSection("MongoDbSettings"));
builder.Services.AddSingleton<IMongoClient>(serviceProvider =>
{
    var mongoDbSettings = builder.Configuration.GetSection("MongoDbSettings").Get<MongoDbSettings>();
    var connectionString = builder.Configuration.GetConnectionString("MongoDbConnection") ?? mongoDbSettings?.ConnectionString ?? "mongodb://localhost:27017";
    return new MongoClient(connectionString);
});
builder.Services.AddSingleton<MongoDbContext>(serviceProvider =>
{
    var mongoClient = serviceProvider.GetRequiredService<IMongoClient>();
    var mongoDbSettings = builder.Configuration.GetSection("MongoDbSettings").Get<MongoDbSettings>();
    var databaseName = mongoDbSettings?.DatabaseName ?? "muachungkhum";
    return new MongoDbContext(mongoClient, databaseName);
});

// Add DatabaseInitializer service
builder.Services.AddSingleton<DatabaseInitializer>();

// Add MediatR for CQRS
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(MuaChungKhum.Application.Handlers.CreateGroupCommandHandler).Assembly));

// Add Repositories
builder.Services.AddScoped<IGroupRepository, GroupRepository>();
builder.Services.AddScoped<IGroupMemberRepository, MuaChungKhum.Infrastructure.Repositories.GroupMemberRepository>();
builder.Services.AddScoped<IUserRepository, MuaChungKhum.Infrastructure.Repositories.UserRepository>();
builder.Services.AddScoped<ISessionRepository, MuaChungKhum.Infrastructure.Repositories.SessionRepository>();
builder.Services.AddScoped<IProductRepository, MuaChungKhum.Infrastructure.Repositories.ProductRepository>();
builder.Services.AddScoped<IProductShareRepository, MuaChungKhum.Infrastructure.Repositories.ProductShareRepository>();
builder.Services.AddScoped<IDebtRepository, MuaChungKhum.Infrastructure.Repositories.DebtRepository>();

// Add Services
builder.Services.AddScoped<IJwtTokenService, MuaChungKhum.Infrastructure.Services.JwtTokenService>();
builder.Services.AddScoped<IPasswordHasher<MongoUser>, PasswordHasher<MongoUser>>();
builder.Services.AddScoped<IDebtCalculationService, MuaChungKhum.Infrastructure.Services.DebtCalculationService>();

builder.Services.AddIdentity<User, IdentityRole<Guid>>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

// Configure JWT
var jwtSettings = builder.Configuration.GetSection("Jwt");
var secretKey = jwtSettings["Key"];
if (string.IsNullOrEmpty(secretKey))
{
    throw new InvalidOperationException("JWT Key is not configured in appsettings.json");
}

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    // Disable claim type mapping to preserve original JWT claim names
    options.MapInboundClaims = false;

    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization();

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Add Controllers
builder.Services.AddControllers();

// Add Swagger with JWT Bearer authentication support
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "MuaChungKhum API",
        Version = "v1",
        Description = "API for group buying and expense splitting application"
    });

    // Add JWT Bearer authentication to Swagger
    options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Enter your JWT token"
    });

    options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// Initialize MongoDB database and create indexes
using (var scope = app.Services.CreateScope())
{
    var dbInitializer = scope.ServiceProvider.GetRequiredService<DatabaseInitializer>();
    await dbInitializer.InitializeDatabaseAsync();

    // Optionally seed sample data in development
    if (app.Environment.IsDevelopment())
    {
        await dbInitializer.SeedSampleDataAsync();
    }
}

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();

// Map Controllers
app.MapControllers();

// API Endpoints

// Health check
app.MapGet("/", () => new { message = "Mua Chung Khum API is running!" });

// MongoDB health check
app.MapGet("/api/health/mongodb", async (MongoDbContext mongoDbContext) =>
{
    try
    {
        // Test basic connection
        await mongoDbContext.Users.Database.RunCommandAsync(new JsonCommand<BsonDocument>("{ ping: 1 }"));

        // Test database access
        var userCount = await mongoDbContext.Users.CountDocumentsAsync(_ => true);
        var groupCount = await mongoDbContext.Groups.CountDocumentsAsync(_ => true);

        return Results.Ok(new {
            status = "Connected",
            message = "MongoDB connection successful",
            database = mongoDbContext.Users.Database.DatabaseNamespace.DatabaseName,
            collections = new {
                Users = userCount,
                Groups = groupCount,
                GroupMembers = await mongoDbContext.GroupMembers.CountDocumentsAsync(_ => true),
                Sessions = await mongoDbContext.Sessions.CountDocumentsAsync(_ => true),
                Products = await mongoDbContext.Products.CountDocumentsAsync(_ => true),
                ProductShares = await mongoDbContext.ProductShares.CountDocumentsAsync(_ => true),
                Debts = await mongoDbContext.Debts.CountDocumentsAsync(_ => true)
            }
        });
    }
    catch (Exception ex)
    {
        return Results.Problem(detail: $"MongoDB connection failed: {ex.Message}", statusCode: 500);
    }
});

// MongoDB test endpoint - create a test user
app.MapPost("/api/test/mongodb/user", async (MongoDbContext mongoDbContext) =>
{
    try
    {
        var testUser = new MongoUser
        {
            UserName = "testuser@example.com",
            Email = "testuser@example.com",
            NormalizedEmail = "TESTUSER@EXAMPLE.COM",
            NormalizedUserName = "TESTUSER@EXAMPLE.COM",
            DisplayName = "Test User",
            CreatedAt = DateTime.UtcNow
        };

        await mongoDbContext.Users.InsertOneAsync(testUser);

        return Results.Ok(new {
            message = "Test user created successfully",
            userId = testUser.Id,
            userName = testUser.UserName
        });
    }
    catch (Exception ex)
    {
        return Results.Problem(detail: $"Failed to create test user: {ex.Message}", statusCode: 500);
    }
});

// MongoDB reinitialize database endpoint - WARNING: This will clear all data!
app.MapPost("/api/admin/mongodb/reinitialize", async (DatabaseInitializer dbInitializer) =>
{
    try
    {
        await dbInitializer.InitializeDatabaseAsync();
        return Results.Ok(new { message = "Database reinitialized successfully" });
    }
    catch (Exception ex)
    {
        return Results.Problem(detail: $"Failed to reinitialize database: {ex.Message}", statusCode: 500);
    }
}).RequireAuthorization();

// MongoDB seed sample data endpoint
app.MapPost("/api/admin/mongodb/seed", async (DatabaseInitializer dbInitializer) =>
{
    try
    {
        await dbInitializer.SeedSampleDataAsync();
        return Results.Ok(new { message = "Sample data seeded successfully" });
    }
    catch (Exception ex)
    {
        return Results.Problem(detail: $"Failed to seed sample data: {ex.Message}", statusCode: 500);
    }
}).RequireAuthorization();

// MongoDB test endpoint - create a test group
app.MapPost("/api/test/mongodb/group", async (MongoDbContext mongoDbContext) =>
{
    try
    {
        // First create a user if none exists
        var users = await mongoDbContext.Users.Find(_ => true).FirstOrDefaultAsync();
        if (users == null)
        {
            var testUser = new MongoUser
            {
                UserName = "testuser@example.com",
                Email = "testuser@example.com",
                NormalizedEmail = "TESTUSER@EXAMPLE.COM",
                NormalizedUserName = "TESTUSER@EXAMPLE.COM",
                DisplayName = "Test User",
                CreatedAt = DateTime.UtcNow
            };
            await mongoDbContext.Users.InsertOneAsync(testUser);
            users = testUser;
        }

        var testGroup = new Group
        {
            Name = "Test Group for MongoDB",
            CreatorId = users.Id,
            CreatedAt = DateTime.UtcNow
        };

        await mongoDbContext.Groups.InsertOneAsync(testGroup);

        return Results.Ok(new {
            message = "Test group created successfully",
            groupId = testGroup.Id,
            groupName = testGroup.Name,
            creatorId = testGroup.CreatorId
        });
    }
    catch (Exception ex)
    {
        return Results.Problem(detail: $"Failed to create test group: {ex.Message}", statusCode: 500);
    }
});

app.Run();