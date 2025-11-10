using Domain.Contracts;
using Domain.Entities.BasketModule;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;

namespace Persistance.Repositories
{
    
    public class BasketRepository(IConnectionMultiplexer connection) : IBasketRepository
    {
        private readonly IDatabase _database = connection.GetDatabase();
        public async Task<CustomerBasket> CreateOrUpdateBasketAsync(CustomerBasket basket, TimeSpan? TimeToLive = null)
        {
            var JesonBasket = System.Text.Json.JsonSerializer.Serialize(basket);
            var ISCreatedOrUpdated =  _database.StringSet(basket.Id, JesonBasket, TimeToLive??TimeSpan.FromDays(1));
            if (ISCreatedOrUpdated)
                return await GetBasketAsync(basket.Id) ?? new CustomerBasket();
            else
                return null;
        }

        public async Task<bool> DeleteBasketAsync(string Id)
         =>await _database.KeyDeleteAsync(Id);

        public async Task<CustomerBasket?> GetBasketAsync(string Key)
        {
            var Basket = await _database.StringGetAsync(Key);
            if (Basket.IsNullOrEmpty) return null;
            else
            {
                return JsonSerializer.Deserialize<CustomerBasket>(Basket);
            }

        }
    }
}
