using Domain.Contracts;
using Domain.Identity_Module;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Persistance.Data.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Persistance.Data.Seeding
{
    public class DataSeeding: IDataSeeding
    {
        private readonly StoreContext _storeContext;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly StoreIdentityDbContext _identityContext;
        public DataSeeding(StoreContext storeContext,
                        UserManager<ApplicationUser> userManager,
                        RoleManager<IdentityRole> roleManager,
                        StoreIdentityDbContext identityContext)
        {
            _storeContext = storeContext;
            _userManager = userManager;
            _roleManager = roleManager;
            _identityContext = identityContext;
        }

        public async Task DataSeedAsync()
        {
            var PendingMigrations = await _storeContext.Database.GetPendingMigrationsAsync();
            if (PendingMigrations.Any())
            {
                _storeContext.Database.Migrate();
            }
            var identityPendingMigrations = await _identityContext.Database.GetPendingMigrationsAsync();
            if (identityPendingMigrations.Any())
            {
                await _identityContext.Database.MigrateAsync();
            }
            #region Seeding Data
            await _storeContext.Database.MigrateAsync();
            #endregion

            await IdentityDataSeedAsync();
        }
        #region Seeding Data

        #endregion



        public async Task IdentityDataSeedAsync()
        {
            try
            {
                // Apply pending migrations for Identity DB
                var identityPendingMigrations = await _identityContext.Database.GetPendingMigrationsAsync();
                if (identityPendingMigrations.Any())
                {
                    await _identityContext.Database.MigrateAsync();
                }

                // Seed Roles
                if (!_roleManager.Roles.Any())
                {
                    await _roleManager.CreateAsync(new IdentityRole("Admin"));
                    await _roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                    await _roleManager.CreateAsync(new IdentityRole("Customer"));
                }

                // Seed Users
                if (!_userManager.Users.Any())
                {
                    var admin = new ApplicationUser
                    {
                        UserName = "admin@shop.com",
                        Email = "admin@shop.com",
                        EmailConfirmed = true,
                        DisplayName = "Admin"
                    };

                    var result = await _userManager.CreateAsync(admin, "Admin@123");

                    if (result.Succeeded)
                    {
                        await _userManager.AddToRoleAsync(admin, "Admin");
                    }

                    var user = new ApplicationUser
                    {
                        UserName = "user@shop.com",
                        Email = "user@shop.com",
                        EmailConfirmed = true,
                        DisplayName = "Customer"
                    };

                    var result2 = await _userManager.CreateAsync(user, "User@123");
                    if (result2.Succeeded)
                    {
                        await _userManager.AddToRoleAsync(user, "Customer");
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error while seeding Identity Data: {ex.Message}");
            }
        }


    }
}
