using MongoDB.Driver;

namespace MuaChungKhum.Infrastructure.Data;

public static class MongoDbReset
{
    public static async Task ResetDatabaseAsync(MongoDbContext context)
    {
        try
        {
            var database = context.Users.Database;

            // Get all collection names
            var collections = await database.ListCollectionNames().ToListAsync();

            // Drop all collections except system collections
            foreach (var collectionName in collections)
            {
                if (!collectionName.StartsWith("system."))
                {
                    await database.DropCollectionAsync(collectionName);
                    Console.WriteLine($"Dropped collection: {collectionName}");
                }
            }

            Console.WriteLine("Database reset completed successfully!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Database reset failed: {ex.Message}");
            throw;
        }
    }
}