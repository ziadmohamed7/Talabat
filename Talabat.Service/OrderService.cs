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
            
            var basket = await _basketRepository.GetBasketAsync(basketId);
            if (basket == null) return null;

            var items = new List<OrderItem>();
            foreach (var item in basket.Items)
            {
                var productItem = await _unitOfWork.Repository<Product>().GetAsync(item.Id);
                var itemOrdered = new ProductItemOrdered(productItem.Id, productItem.Name, productItem.PictureUrl);
                var orderItem = new OrderItem(itemOrdered, productItem.Price, item.Quantity);
                items.Add(orderItem);
            }

           
            var deliveryMethod = await _unitOfWork.Repository<DeliveryMethod>().GetAsync(deliveryMethodId);

            
            var subtotal = items.Sum(item => item.Price * item.Quantity);


            var order = new Order(buyerEmail, shippingAddress, deliveryMethod, items, subtotal);
            order.AddressId = addressId; 

          
            _unitOfWork.Repository<Order>().Add(order);
            
           
            var result = await _unitOfWork.CompleteAsync();

            if (result <= 0) return null;

            return order;
        }
    }
}
