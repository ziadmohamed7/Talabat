using Talabat.Core.Entities;

namespace Talabat.Core.Services.Contract
{
    public interface IOrderService
    {
        Task<object?> CreateOrderAsync(string buyerEmail, int deliveryMethod, string basketId, Talabat.Core.Entities.OrderAggregate.Address shippingAddress, int? addressId = null);
    }
}
