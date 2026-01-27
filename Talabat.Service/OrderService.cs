using Talabat.Core.Entities;
using Talabat.Core.Entities.OrderAggregate;
using Talabat.Core.Repository.Contract;
using Talabat.Core.Services.Contract;

namespace Talabat.Service
{
    public class OrderService : IOrderService
    {
        private readonly IBasketRepository _basketRepository;
        private readonly IUnitOfWork _unitOfWork;

        public OrderService(IBasketRepository basketRepository, IUnitOfWork unitOfWork)
        {
            _basketRepository = basketRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<object?> CreateOrderAsync(string buyerEmail, int deliveryMethodId, string basketId, Talabat.Core.Entities.OrderAggregate.Address shippingAddress, int? addressId = null)
        {
            // 1. Get Basket
            var basket = await _basketRepository.GetBasketAsync(basketId);
            if (basket == null) return null;

            // 2. Get Items from Product Repo (to ensure prices are correct)
            var items = new List<OrderItem>();
            foreach (var item in basket.Items)
            {
                var productItem = await _unitOfWork.Repository<Product>().GetAsync(item.Id);
                var itemOrdered = new ProductItemOrdered(productItem.Id, productItem.Name, productItem.PictureUrl);
                var orderItem = new OrderItem(itemOrdered, productItem.Price, item.Quantity);
                items.Add(orderItem);
            }

            // 3. Get Delivery Method
            var deliveryMethod = await _unitOfWork.Repository<DeliveryMethod>().GetAsync(deliveryMethodId);

            // 4. Calculate Subtotal
            var subtotal = items.Sum(item => item.Price * item.Quantity);

            // 5. Create Order
            var order = new Order(buyerEmail, shippingAddress, deliveryMethod, items, subtotal);
            order.AddressId = addressId; // Link to user's address

            // 6. Save to DB
            _unitOfWork.Repository<Order>().Add(order);
            
            // 7. Save Changes
            var result = await _unitOfWork.CompleteAsync();

            if (result <= 0) return null;

            // 8. Delete Basket (Optional, but good practice)
            // await _basketRepository.DeleteBasketAsync(basketId);

            return order;
        }
    }
}
