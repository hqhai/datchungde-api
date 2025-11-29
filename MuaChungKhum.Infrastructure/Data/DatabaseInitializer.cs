using MongoDB.Driver;
using MuaChungKhum.Domain.Entities;

namespace MuaChungKhum.Infrastructure.Data;

public class DatabaseInitializer
{
    private readonly MongoDbContext _context;

    public DatabaseInitializer(MongoDbContext context)
    {
        _context = context;
    }

    public async Task InitializeDatabaseAsync()
    {
        try
        {
            // Get list of all collections
            var collections = await _context.Users.Database.ListCollectionNames().ToListAsync();

            // Create collections if they don't exist
            if (!collections.Contains("Users"))
            {
                await _context.Users.Database.CreateCollectionAsync("Users");
                Console.WriteLine("Created 'Users' collection");
            }

            if (!collections.Contains("Groups"))
            {
                await _context.Users.Database.CreateCollectionAsync("Groups");
                Console.WriteLine("Created 'Groups' collection");
            }

            if (!collections.Contains("GroupMembers"))
            {
                await _context.Users.Database.CreateCollectionAsync("GroupMembers");
                Console.WriteLine("Created 'GroupMembers' collection");
            }

            if (!collections.Contains("Sessions"))
            {
                await _context.Users.Database.CreateCollectionAsync("Sessions");
                Console.WriteLine("Created 'Sessions' collection");
            }

            if (!collections.Contains("Products"))
            {
                await _context.Users.Database.CreateCollectionAsync("Products");
                Console.WriteLine("Created 'Products' collection");
            }

            if (!collections.Contains("ProductShares"))
            {
                await _context.Users.Database.CreateCollectionAsync("ProductShares");
                Console.WriteLine("Created 'ProductShares' collection");
            }

            if (!collections.Contains("Debts"))
            {
                await _context.Users.Database.CreateCollectionAsync("Debts");
                Console.WriteLine("Created 'Debts' collection");
            }

            // Create indexes
            await CreateIndexesAsync();

            Console.WriteLine("Database initialization completed successfully!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Database initialization failed: {ex.Message}");
            throw;
        }
    }

    private async Task CreateIndexesAsync()
    {
        // Unique index for GroupMember (GroupId, UserId)
        var groupMemberKeys = Builders<GroupMember>.IndexKeys
            .Ascending(g => g.GroupId)
            .Ascending(g => g.UserId);

        var groupMemberIndexModel = new CreateIndexModel<GroupMember>(groupMemberKeys,
            new CreateIndexOptions { Unique = true });

        try
        {
            await _context.GroupMembers.Indexes.CreateOneAsync(groupMemberIndexModel);
            Console.WriteLine("Created unique index on GroupMembers (GroupId, UserId)");
        }
        catch (MongoCommandException ex) when (ex.CodeName == "IndexKeySpecsConflict")
        {
            Console.WriteLine("Index already exists on GroupMembers");
        }

        // Index for Groups by CreatorId
        var groupCreatorKeys = Builders<Group>.IndexKeys.Ascending(g => g.CreatorId);
        await _context.Groups.Indexes.CreateOneAsync(new CreateIndexModel<Group>(groupCreatorKeys));
        Console.WriteLine("Created index on Groups (CreatorId)");

        // Index for Sessions by GroupId
        var sessionGroupKeys = Builders<Session>.IndexKeys.Ascending(s => s.GroupId);
        await _context.Sessions.Indexes.CreateOneAsync(new CreateIndexModel<Session>(sessionGroupKeys));
        Console.WriteLine("Created index on Sessions (GroupId)");

        // Index for Products by SessionId
        var productSessionKeys = Builders<Product>.IndexKeys.Ascending(p => p.SessionId);
        await _context.Products.Indexes.CreateOneAsync(new CreateIndexModel<Product>(productSessionKeys));
        Console.WriteLine("Created index on Products (SessionId)");

        // Index for ProductShares by ProductId
        var productShareKeys = Builders<ProductShare>.IndexKeys.Ascending(p => p.ProductId);
        await _context.ProductShares.Indexes.CreateOneAsync(new CreateIndexModel<ProductShare>(productShareKeys));
        Console.WriteLine("Created index on ProductShares (ProductId)");

        // Index for ProductShares by UserId
        var productShareUserKeys = Builders<ProductShare>.IndexKeys.Ascending(p => p.UserId);
        await _context.ProductShares.Indexes.CreateOneAsync(new CreateIndexModel<ProductShare>(productShareUserKeys));
        Console.WriteLine("Created index on ProductShares (UserId)");

        // Index for Debts by SessionId
        var debtSessionKeys = Builders<Debt>.IndexKeys.Ascending(d => d.SessionId);
        await _context.Debts.Indexes.CreateOneAsync(new CreateIndexModel<Debt>(debtSessionKeys));
        Console.WriteLine("Created index on Debts (SessionId)");

        // Index for Debts by DebtorId
        var debtDebtorKeys = Builders<Debt>.IndexKeys.Ascending(d => d.DebtorId);
        await _context.Debts.Indexes.CreateOneAsync(new CreateIndexModel<Debt>(debtDebtorKeys));
        Console.WriteLine("Created index on Debts (DebtorId)");

        // Index for Debts by CreditorId
        var debtCreditorKeys = Builders<Debt>.IndexKeys.Ascending(d => d.CreditorId);
        await _context.Debts.Indexes.CreateOneAsync(new CreateIndexModel<Debt>(debtCreditorKeys));
        Console.WriteLine("Created index on Debts (CreditorId)");

        // Compound index for Debts (SessionId, IsPaid) for efficient queries
        var debtSessionPaidKeys = Builders<Debt>.IndexKeys
            .Ascending(d => d.SessionId)
            .Ascending(d => d.IsPaid);
        await _context.Debts.Indexes.CreateOneAsync(new CreateIndexModel<Debt>(debtSessionPaidKeys));
        Console.WriteLine("Created compound index on Debts (SessionId, IsPaid)");

        // Index for Users by Email for quick lookups
        var userEmailKeys = Builders<MongoUser>.IndexKeys.Ascending(u => u.Email);
        await _context.Users.Indexes.CreateOneAsync(new CreateIndexModel<MongoUser>(userEmailKeys));
        Console.WriteLine("Created index on Users (Email)");

        // Index for Users by UserName for quick lookups
        var userNameKeys = Builders<MongoUser>.IndexKeys.Ascending(u => u.UserName);
        await _context.Users.Indexes.CreateOneAsync(new CreateIndexModel<MongoUser>(userNameKeys));
        Console.WriteLine("Created index on Users (UserName)");

        // Unique index for Users Email
        var userEmailUniqueKeys = Builders<MongoUser>.IndexKeys.Ascending(u => u.NormalizedEmail);
        try
        {
            await _context.Users.Indexes.CreateOneAsync(new CreateIndexModel<MongoUser>(
                userEmailUniqueKeys,
                new CreateIndexOptions { Unique = true, Name = "NormalizedEmail_unique" }));
            Console.WriteLine("Created unique index on Users (NormalizedEmail)");
        }
        catch (MongoCommandException ex) when (ex.CodeName == "IndexKeySpecsConflict")
        {
            Console.WriteLine("Unique index already exists on Users (NormalizedEmail)");
        }

        // Unique index for Users UserName
        var userUserNameUniqueKeys = Builders<MongoUser>.IndexKeys.Ascending(u => u.NormalizedUserName);
        try
        {
            await _context.Users.Indexes.CreateOneAsync(new CreateIndexModel<MongoUser>(
                userUserNameUniqueKeys,
                new CreateIndexOptions { Unique = true, Name = "NormalizedUserName_unique" }));
            Console.WriteLine("Created unique index on Users (NormalizedUserName)");
        }
        catch (MongoCommandException ex) when (ex.CodeName == "IndexKeySpecsConflict")
        {
            Console.WriteLine("Unique index already exists on Users (NormalizedUserName)");
        }
    }

    public async Task SeedSampleDataAsync()
    {
        try
        {
            // Check if data already exists
            var userCount = await _context.Users.CountDocumentsAsync(_ => true);
            if (userCount > 0)
            {
                Console.WriteLine("Database already contains data. Skipping seeding.");
                return;
            }

            // Create sample users
            var sampleUsers = new List<MongoUser>
            {
                new MongoUser
                {
                    UserName = "admin@muachungkhum.com",
                    Email = "admin@muachungkhum.com",
                    NormalizedEmail = "ADMIN@MUACHUNGKHUM.COM",
                    NormalizedUserName = "ADMIN@MUACHUNGKHUM.COM",
                    DisplayName = "Admin User",
                    PasswordHash = "AQAAAAEAACcQAAAAEH6D1W5xN4lJJ5OdK9lAWKrGWW1y+2mu55uZ2liJZeTnAxmxQ9Yw", // Password123
                    SecurityStamp = Guid.NewGuid().ToString(),
                    CreatedAt = DateTime.UtcNow
                },
                new MongoUser
                {
                    UserName = "user1@example.com",
                    Email = "user1@example.com",
                    NormalizedEmail = "USER1@EXAMPLE.COM",
                    NormalizedUserName = "USER1@EXAMPLE.COM",
                    DisplayName = "User One",
                    PasswordHash = "AQAAAAEAACcQAAAAEH6D1W5xN4lJJ5OdK9lAWKrGWW1y+2mu55uZ2liJZeTnAxmxQ9Yw", // Password123
                    SecurityStamp = Guid.NewGuid().ToString(),
                    CreatedAt = DateTime.UtcNow
                },
                new MongoUser
                {
                    UserName = "user2@example.com",
                    Email = "user2@example.com",
                    NormalizedEmail = "USER2@EXAMPLE.COM",
                    NormalizedUserName = "USER2@EXAMPLE.COM",
                    DisplayName = "User Two",
                    PasswordHash = "AQAAAAEAACcQAAAAEH6D1W5xN4lJJ5OdK9lAWKrGWW1y+2mu55uZ2liJZeTnAxmxQ9Yw", // Password123
                    SecurityStamp = Guid.NewGuid().ToString(),
                    CreatedAt = DateTime.UtcNow
                }
            };

            await _context.Users.InsertManyAsync(sampleUsers);
            Console.WriteLine($"Created {sampleUsers.Count} sample users");

            // Create sample groups
            var adminUser = sampleUsers[0];
            var user1 = sampleUsers[1];
            var user2 = sampleUsers[2];

            var sampleGroups = new List<Group>
            {
                new Group
                {
                    Name = "Mua chung văn phòng phẩm",
                    CreatorId = adminUser.Id,
                    CreatedAt = DateTime.UtcNow
                },
                new Group
                {
                    Name = "Nhóm ăn trưa văn phòng",
                    CreatorId = user1.Id,
                    CreatedAt = DateTime.UtcNow
                }
            };

            await _context.Groups.InsertManyAsync(sampleGroups);
            Console.WriteLine($"Created {sampleGroups.Count} sample groups");

            // Create group members
            var groupMembers = new List<GroupMember>
            {
                // Group 1 members
                new GroupMember
                {
                    GroupId = sampleGroups[0].Id,
                    UserId = adminUser.Id,
                    Role = "Admin",
                    JoinedAt = DateTime.UtcNow
                },
                new GroupMember
                {
                    GroupId = sampleGroups[0].Id,
                    UserId = user1.Id,
                    Role = "Member",
                    JoinedAt = DateTime.UtcNow
                },
                new GroupMember
                {
                    GroupId = sampleGroups[0].Id,
                    UserId = user2.Id,
                    Role = "Member",
                    JoinedAt = DateTime.UtcNow
                },
                // Group 2 members
                new GroupMember
                {
                    GroupId = sampleGroups[1].Id,
                    UserId = user1.Id,
                    Role = "Admin",
                    JoinedAt = DateTime.UtcNow
                },
                new GroupMember
                {
                    GroupId = sampleGroups[1].Id,
                    UserId = adminUser.Id,
                    Role = "Member",
                    JoinedAt = DateTime.UtcNow
                }
            };

            await _context.GroupMembers.InsertManyAsync(groupMembers);
            Console.WriteLine($"Created {groupMembers.Count} group memberships");

            // Create sample sessions
            var sampleSessions = new List<Session>
            {
                new Session
                {
                    GroupId = sampleGroups[0].Id,
                    Name = "Đơn hàng tháng 12",
                    BuyerId = adminUser.Id,
                    Status = "Active",
                    CreatedAt = DateTime.UtcNow
                },
                new Session
                {
                    GroupId = sampleGroups[1].Id,
                    Name = "Đặt cơm trưa hôm nay",
                    BuyerId = user1.Id,
                    Status = "Active",
                    CreatedAt = DateTime.UtcNow
                }
            };

            await _context.Sessions.InsertManyAsync(sampleSessions);
            Console.WriteLine($"Created {sampleSessions.Count} sample sessions");

            // Create sample products
            var sampleProducts = new List<Product>
            {
                new Product
                {
                    SessionId = sampleSessions[0].Id,
                    Name = "Giấy A4 Double A (Ream)",
                    Price = 75000,
                    Quantity = 5,
                    CreatedAt = DateTime.UtcNow
                },
                new Product
                {
                    SessionId = sampleSessions[0].Id,
                    Name = "Bút bi Muji 0.5mm",
                    Price = 12000,
                    Quantity = 20,
                    CreatedAt = DateTime.UtcNow
                },
                new Product
                {
                    SessionId = sampleSessions[1].Id,
                    Name = "Cơm sườn",
                    Price = 35000,
                    Quantity = 5,
                    CreatedAt = DateTime.UtcNow
                },
                new Product
                {
                    SessionId = sampleSessions[1].Id,
                    Name = "Cơm gà xé phay",
                    Price = 40000,
                    Quantity = 3,
                    CreatedAt = DateTime.UtcNow
                }
            };

            await _context.Products.InsertManyAsync(sampleProducts);
            Console.WriteLine($"Created {sampleProducts.Count} sample products");

            Console.WriteLine("Sample data seeding completed successfully!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Sample data seeding failed: {ex.Message}");
            throw;
        }
    }
}