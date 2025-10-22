
using Domain.Contracts;
using E_Commerce.CustomMiddleware;
using Microsoft.EntityFrameworkCore;
using Persistance;
using Persistance.Repositories;
using Persistance.Repositories;
using System.Threading.Tasks;

namespace E_Commerce
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            #region Configure Services
           // builder.Services.AddScoped<IDataSeeding, DataSeeding>();
            builder.Services.AddScoped<IDbInitializer,Dbinitalizer>();

            builder.Services.AddDbContext<Persistance.Data.StoreContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });
            builder.Services.AddAutoMapper(x=>x.AddProfile(new Service.MappingProfiles()));
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<ServiceAbstraction.IServiceManger,Service.ServiceManger>();
            //builder.Services.AddTransient<PictureUrlReselver>();
            #endregion

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();
            await InitializeDbAsync (app);
            app.UseMiddleware<CustomExceptionHandlerMiddleware>();
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();

            async Task InitializeDbAsync (WebApplication app)
            { 
                using var scope = app.Services.CreateScope();
                var dbInitializer = scope.ServiceProvider.GetRequiredService<IDbInitializer>();
                await dbInitializer.InitializeAsync();
            }
        }
    }
}
