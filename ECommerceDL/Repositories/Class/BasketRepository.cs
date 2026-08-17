using ECommerceDL.Entities;
using ECommerceDL.Repositories.Interface;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ECommerceDL.Repositories.Class
{
    public class BasketRepository : IBasketRepository
    {
        private readonly IDatabase _database;

        public BasketRepository(IConnectionMultiplexer connection)
        {
            _database = connection.GetDatabase();
        }

        public async Task<bool> DeleteBasketAsync(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return false;

            return await _database.KeyDeleteAsync(id);
        }

        public async Task<CustomerBasket?> GetBasketAsync(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return null;

            var basket = await _database.StringGetAsync(id);
            return basket.IsNullOrEmpty ? null : JsonSerializer.Deserialize<CustomerBasket>(basket!);
        }

        public async Task<CustomerBasket?> ManageBasketAsync(CustomerBasket basket, TimeSpan timeToLive = default)
        {
            var jsonBasket = JsonSerializer.Serialize(basket);
            var success = await _database.StringSetAsync(
                basket.ID,
                jsonBasket,
                timeToLive == default ? TimeSpan.FromDays(7) : timeToLive);

            return success ? basket : null;
        }
    }
}
