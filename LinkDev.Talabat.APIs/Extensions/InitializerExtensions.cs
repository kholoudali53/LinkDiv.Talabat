using LinkDev.Talabat.Domain.Contracts;

namespace LinkDev.Talabat.APIs.Extensions
{
    public static class InitializerExtensions
    {
        public static async Task<WebApplication> InitializeStoreContextAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var services = scope.ServiceProvider;
            var storeDbContextInitialize = services.GetRequiredService<IStoreDbContextInitialize>();

            var loggerFactory = services.GetRequiredService<ILoggerFactory>();
            try
            {
                await storeDbContextInitialize.UpdateDbAsync();
                await storeDbContextInitialize.SeedAsync();
            }
            catch (Exception ex)
            {
                var logger = loggerFactory.CreateLogger<Program>();
                logger.LogError(ex, "There are problems during migrations !");
                throw;
            }

            return app;
        }
    }
}
