using Domain.Contracts;
using E_Commerce.CustomMiddleware;
using Persistance.Data.Seeding;

namespace E_Commerce.Extations
{
    public static class WebApplicationServicesExtensions
    {
        public static async Task SeedDataBaseAsync(this WebApplication app)
        {
            await app.InitializeDbAsync();
        }
        public static async Task<WebApplication> InitializeDbAsync(this WebApplication app)
        {

            using var scope = app.Services.CreateScope();
            var dbInitializer = scope.ServiceProvider.GetRequiredService<IDataSeeding>();
            await dbInitializer.DataSeedAsync();
            await dbInitializer.IdentityDataSeedAsync();
           
           return app;
        }

        public static WebApplication UseCustomeMiddleWareExceptions(this WebApplication app)
        {
            app.UseMiddleware<CustomExceptionHandlerMiddleware>();
            return app;
        }
    }
}
