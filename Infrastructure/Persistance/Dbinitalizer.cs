using Domain.Contracts;
using Domain.Entities.ProductModule;
using Microsoft.EntityFrameworkCore;
using Persistance.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistance
{
    public class Dbinitalizer : IDbInitializer
    {
        private readonly StoreContext _storeContext;

        public Dbinitalizer(StoreContext storeContext)
        {
            _storeContext = storeContext;
        }

        public async Task IdentityDataSeed()
        {
            await Task.CompletedTask;
        }

        public async Task InitializeAsync()
        {
            try
            {
                #region For Updated Database
                if (_storeContext.Database.GetPendingMigrations().Any())
                {
                    await _storeContext.Database.MigrateAsync();
                }
                #endregion
                #region ProductTypes
                if (!_storeContext.ProductTypes.Any())
                {
                    var typesData = await File.ReadAllTextAsync("D:\\C#\\Course Route\\session45API\\E-Commerce\\Infrastructure\\Persistance\\Data\\Seeding\\types.json");

                    var types = System.Text.Json.JsonSerializer.Deserialize<List<ProductType>>(typesData);

                    if (types is not null && types.Any())
                    {
                        await _storeContext.ProductTypes.AddRangeAsync(types);
                        await _storeContext.SaveChangesAsync();
                    }
                }
                #endregion
                #region ProductBrands
                if (!_storeContext.ProductBrands.Any())
                {

                    var BrandsData = await File.ReadAllTextAsync("D:\\C#\\Course Route\\session45API\\E-Commerce\\Infrastructure\\Persistance\\Data\\Seeding\\brands.json");

                    var brands = System.Text.Json.JsonSerializer.Deserialize<List<ProductBrand>>(BrandsData);

                    if (brands is not null && brands.Any())
                    {
                        await _storeContext.ProductBrands.AddRangeAsync(brands);
                        await _storeContext.SaveChangesAsync();
                    }
                }
                #endregion
                #region Product
                if (!_storeContext.Products.Any())
                {
                    var ProductsData = await File.ReadAllTextAsync("D:\\C#\\Course Route\\session45API\\E-Commerce\\Infrastructure\\Persistance\\Data\\Seeding\\products.json");
                    var products = System.Text.Json.JsonSerializer.Deserialize<List<Product>>(ProductsData);

                    if (products is not null && products.Any())
                    {
                        await _storeContext.Products.AddRangeAsync(products);
                        await _storeContext.SaveChangesAsync();
                    }
                }
                #endregion
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
