using Domain.Contracts;
using Domain.Identity_Module; 
using E_Commerce.CustomMiddleware;
using E_Commerce.Extations;
using E_Commerce.Factories;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Persistance;
using Persistance.Data;
using Persistance.Repositories;
using Shared.ErrorModels;
using StackExchange.Redis;
using System.Threading.Tasks;

namespace E_Commerce
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);


            #region Configure Services
            builder.Services.AddInfraStructureServices(builder.Configuration);
            builder.Services.AddCoreServices();
            builder.Services.AddPresentationServices();
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
                .AddEntityFrameworkStores<StoreContext>()
                .AddDefaultTokenProviders();
            //builder.Services.AddAutoMapper(x=>x.AddProfile(new Service.MappingProfiles()));
            builder.Services.AddScoped<IBasketRepository, BasketRepository>();
            builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
            {
               
                return ConnectionMultiplexer.Connect(builder.Configuration.GetConnectionString("RedisConnection"));
            });
            #endregion
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            #region Build
            var app = builder.Build();
            #endregion
            await app.SeedDataBaseAsync();
            #region MiddleWares
            //app.UseCustomeMiddleWareExceptions();
            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage(); 
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            else
            {
                app.UseExceptionHandler("/Error");
            }

            await app.InitializeDbAsync();
           
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();

           
            #endregion



        }
    }
}
