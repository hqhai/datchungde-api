using Microsoft.Extensions.Configuration;
using MongoDB.Driver;
using MongoDB.Bson;
using MuaChungKhum.Infrastructure.Data;
using MuaChungKhum.Infrastructure.Configuration;

namespace MuaChungKhum.Tools;

public class CliTool
{
    public static async Task RunAsync(string[] args)
    {
        if (args.Length == 0)
        {
            Console.WriteLine("Usage:");
            Console.WriteLine("  --init     Initialize database");
            Console.WriteLine("  --reset    Reset database");
            Console.WriteLine("  --seed     Seed sample data");
            Console.WriteLine("  --status   Check database status");
            return;
        }

        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile("../MuaChungKhum.API/appsettings.json", optional: true)
            .Build();

        var mongoDbSettings = configuration.GetSection("MongoDbSettings").Get<MongoDbSettings>();
        var connectionString = configuration.GetConnectionString("MongoDbConnection") ?? mongoDbSettings?.ConnectionString ?? "mongodb://localhost:27017";
        var databaseName = mongoDbSettings?.DatabaseName ?? "muachungkhum";

        var mongoClient = new MongoClient(connectionString);
        var context = new MongoDbContext(mongoClient, databaseName);
        var dbInitializer = new DatabaseInitializer(context);

        var command = args[0].ToLower();

        try
        {
            switch (command)
            {
                case "--init":
                    Console.WriteLine("Initializing database...");
                    await dbInitializer.InitializeDatabaseAsync();
                    Console.WriteLine("Database initialized successfully!");
                    break;

                case "--reset":
                    Console.Write("⚠️  WARNING: This will delete ALL data. Are you sure? (y/N): ");
                    var confirm = Console.ReadLine();
                    if (confirm?.ToLower() == "y")
                    {
                        Console.WriteLine("Resetting database...");
                        await MongoDbReset.ResetDatabaseAsync(context);
                        await dbInitializer.InitializeDatabaseAsync();
                        Console.WriteLine("Database reset successfully!");
                    }
                    else
                    {
                        Console.WriteLine("Operation cancelled.");
                    }
                    break;

                case "--seed":
                    Console.WriteLine("Seeding sample data...");
                    await dbInitializer.SeedSampleDataAsync();
                    Console.WriteLine("Sample data seeded successfully!");
                    break;

                case "--status":
                    await CheckDatabaseStatusAsync(context);
                    break;

                default:
                    Console.WriteLine($"Unknown command: {command}");
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }

    private static async Task CheckDatabaseStatusAsync(MongoDbContext context)
    {
        var database = context.Users.Database;

        Console.WriteLine("\n=== DATABASE STATUS ===\n");

        // List all collections
        var collections = await database.ListCollectionNames().ToListAsync();
        Console.WriteLine($"Collections count: {collections.Count}");

        foreach (var collection in collections.OrderBy(c => c))
        {
            var count = await database.GetCollection<object>(collection).CountDocumentsAsync(FilterDefinition<object>.Empty);
            Console.WriteLine($"  • {collection}: {count:N0} documents");
        }

        // Check indexes
        Console.WriteLine("\n=== INDEXES ===\n");

        var userIndexes = await context.Users.Indexes.List().ToListAsync();
        Console.WriteLine($"Users collection indexes: {userIndexes.Count}");

        var groupIndexes = await context.Groups.Indexes.List().ToListAsync();
        Console.WriteLine($"Groups collection indexes: {groupIndexes.Count}");

        var groupMemberIndexes = await context.GroupMembers.Indexes.List().ToListAsync();
        Console.WriteLine($"GroupMembers collection indexes: {groupMemberIndexes.Count}");

        // Database size info
        var stats = await database.RunCommandAsync<BsonDocument>("{ dbStats: 1 }");
        Console.WriteLine($"\nDatabase size: {stats["dataSize"].ToDouble() / 1024 / 1024:F2} MB");
        Console.WriteLine($"Index size: {stats["indexSize"].ToDouble() / 1024 / 1024:F2} MB");
    }
}