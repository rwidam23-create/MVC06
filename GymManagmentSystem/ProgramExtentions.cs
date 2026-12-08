using GymManagmentSystem;
using GymManagmentSystem.Context;
using Microsoft.EntityFrameworkCore;
using MVC04.DataSeeding;
using System.Runtime.CompilerServices;

namespace MVC04
{
    public static class ProgramExtentions
    {
        public static async Task MigrateAndSeedAsync( this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<GymDBContext>(); 
            var Logger=scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
            var Pending=(await dbContext.Database.GetPendingMigrationsAsync()).ToList();
            if(Pending.Count > 0)
            {
                Logger.LogInformation("Applying {count} pending Migration....",Pending.Count);
                await dbContext.Database.MigrateAsync();

            }
            var seedpath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "Files");
            await GymDataSeeding.SeedAsync(dbContext, seedpath, Logger);
        }
    }
}
