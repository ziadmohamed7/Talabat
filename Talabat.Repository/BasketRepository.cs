using System.Text.Json;
using StackExchange.Redis;
using Talabat.Core.Entities;
using Talabat.Core.Repository.Contract;

namespace Talabat.Repository;

public class BasketRepository : IBasketRepository
{
    private readonly IDatabase _database;
    
    public BasketRepository(IConnectionMultiplexer  redis)
    {
        // now I have redis database access 
        _database = redis.GetDatabase();
    }
    
    public async Task<CustomerBasket?> GetBasketAsync(string basketId)
    {
        var BasketData = await _database.StringGetAsync(basketId);
        return BasketData.IsNullOrEmpty? null : JsonSerializer.Deserialize<CustomerBasket>(BasketData) ;
    }

    public async Task<CustomerBasket?> UpdateBasketAsync(CustomerBasket customerBasket)
    {
        var createdOrUpdated =await  _database.StringSetAsync(customerBasket.Id , JsonSerializer.Serialize(customerBasket),TimeSpan.FromDays(30));

        if (!createdOrUpdated)
        {
            return null;
        }

        return await GetBasketAsync(customerBasket.Id);
    }

    public async Task<bool> DeleteBasket(string basketId)
    {
        return await _database.KeyDeleteAsync(basketId);
    }
}