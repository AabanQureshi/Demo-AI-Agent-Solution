using Demo_AI_Agent.Data.DbModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
namespace Demo_AI_Agent.Data
{
    public static class DbInitializer
    {
        public static void InitializeDatabase(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AIAgentDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DbInitializer");

            try
            {
                db.Database.Migrate(); // applies migrations automatically
                logger.LogInformation("✅ Database migrated successfully.");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "❌ Database migration failed.");
            }
        }
    }

}
