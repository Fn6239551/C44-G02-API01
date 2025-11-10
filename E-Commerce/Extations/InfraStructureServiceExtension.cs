using Domain.Contracts;
using Domain.Identity_Module;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Persistance;
using Persistance.Data;
using Persistance.Data.Identity;
using Persistance.Data.Seeding;
using Persistance.Repositories;

namespace E_Commerce.Extations
{
    public static class InfraStructureServiceExtension
    {
        public static IServiceCollection AddInfraStructureServices(this IServiceCollection Services,IConfiguration configuration)
        {
           Services.AddScoped<IDataSeeding, DataSeeding>();
           Services.AddScoped<IUnitOfWork, UnitOfWork>();
           Services.AddDbContext<Persistance.Data.StoreContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
            });
            Services.AddDbContext<StoreIdentityDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("IdentityConnection"));
            });
            Services.AddIdentityCore<ApplicationUser>()
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<StoreIdentityDbContext>();
            return Services;
        }
    }
}
