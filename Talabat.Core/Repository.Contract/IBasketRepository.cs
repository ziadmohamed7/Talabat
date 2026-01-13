using Talabat.Core.Entities;

namespace Talabat.Core.Repository.Contract;

public interface IBasketRepository
{
    Task<CustomerBasket?> GetBasketAsync(string basketId);

    Task<CustomerBasket?> UpdateBasketAsync(CustomerBasket customerBasket);

    Task<bool> DeleteBasket(string basketId);
    
}