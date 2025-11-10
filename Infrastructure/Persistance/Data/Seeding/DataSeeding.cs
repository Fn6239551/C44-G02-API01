using Domain.Contracts;
using Domain.Identity_Module;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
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

            await IdentityDataSeed();
        }
        #region Seeding Data

        #endregion


        public async Task IdentityDataSeed()
        {
            try
            {
                if (!_roleManager.Roles.Any())
                {
                    await _roleManager.CreateAsync(new IdentityRole("Admin"));
                    await _roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                }
                if (!_userManager.Users.Any())
                {
                    var User01 = new ApplicationUser()
                    {
                        Email = "mohamed@example.com",
                        DisplayName = "Mohamed",
                        PhoneNumber = "123456789",
                        UserName = "MohamedAli",
                        EmailConfirmed = true
                    };
                    var User02 = new ApplicationUser()
                    {
                        Email = "Salma@example.com",
                        DisplayName = "Salma Ali",
                        PhoneNumber = "123456789",
                        UserName = "Salma Ali",
                        EmailConfirmed = true
                    };
                    await _userManager.CreateAsync(User01, "P@ssw0rd");
                    await _userManager.CreateAsync(User02, "P@ssw0rd");
                    //--------------------------------------Add To Role
                    await _userManager.AddToRoleAsync(User01, "Admin");
                    await _userManager.AddToRoleAsync(User02, "SuperAdmin");

                }
            } catch (Exception) {
                throw;    
            }
        }
    }
}
