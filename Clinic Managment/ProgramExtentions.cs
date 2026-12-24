using Clinic_Managment.Contexts;
using Clinic_Managment.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace Clinic_Managment
{
    public static class ProgramExtentions
    {
        public static async Task MigrateAndSeedAsync(this WebApplication app)
          {
            var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<ClinicDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

            var pendingMigrations = (await dbContext.Database.GetPendingMigrationsAsync()).ToList();
            if(pendingMigrations.Count > 0)
            {
                logger.LogInformation($"Applying {pendingMigrations.Count} pending migrations");
                await dbContext.Database.MigrateAsync();
            }

            var filesPath = Path.Combine(app.Environment.ContentRootPath, "DataSeeding", "Files");
            await ClinicDataSeeding.SeedAsync(dbContext, filesPath, logger);
        }
    }
}
