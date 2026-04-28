using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public static class DbInitializer
{
    public static async Task InitializeAsync(AppDbContext db)
    {
        // For this article/demo project we use EnsureCreated so the project runs immediately.
        // In production, replace this with EF Core migrations.
        await db.Database.EnsureCreatedAsync();
    }
}
