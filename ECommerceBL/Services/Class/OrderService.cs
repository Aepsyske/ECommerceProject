using ECommerceBL.Services.Interface;
using ECommerceBL.ViewModels.BasketVM;
using ECommerceBL.ViewModels.OrderVM;
using ECommerceDL.Entities;
using ECommerceDL.Repositories.Class;
using ECommerceDL.Repositories.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceBL.Services.Class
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
        public async Task<bool> AddOrderAsync(string BasketID, AddOrderViewModel model)
        {
            var basket = await _basketRepository.GetBasketAsync(BasketID);
            if (basket is null || !basket.Items.Any()) throw new Exception("Can't Place Order With An Empty Basket!");

            var items = basket.Items.Select(o => new OrderItem
            {
                ProductID = o.ProductID,
                Quantity = o.Quantity,
                ProductName = o.ProductName,
                UnitPrice = o.Price
            }).ToList();

            var order = new Order
            {
                ID = Guid.NewGuid(),
                OrderNumber = await GenerateOrderNumber(),
                CustomerEmail = model.CustomerEmail,
                PhoneNumber = model.PhoneNumber,
                OrderDate = DateTime.Now,
                Status = OrderStatus.Pending,
                ShippingAddress = new Address
                {
                    Country = model.Country,
                    City = model.City,
                    Street = model.Street,
                },
                Items = items,
                TotalAmount = items.Sum(o => o.Quantity * o.UnitPrice)
            };

            await _unitOfWork.GetRepository<Order, Guid>().AddAsync(order);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<GetOrdersListViewModel>> GetAllOrdersAsync()
        {
            var orders = await _unitOfWork.GetRepository<Order, Guid>().GetAllAsync(null, o => o.Items);

            return orders.Select(order => new GetOrdersListViewModel
            {
                ID = order.ID,
                OrderNumber = order.OrderNumber,
                CustomerEmail = order.CustomerEmail,
                OrderDate = order.OrderDate,
                Status = order.Status,
                TotalAmount = order.TotalAmount,
                TotalItems = order.Items.Sum(i => i.Quantity)
            });
        }

        public async Task<GetOrderViewModel?> GetOrderByIdAsync(Guid orderId)
        {
            var order = await _unitOfWork.GetRepository<Order, Guid>().GetByIDAsync(orderId, o => o.Items);
            if (order == null) return null;

            return new GetOrderViewModel
            {
                ID = order.ID,
                OrderNumber = order.OrderNumber,
                CustomerEmail = order.CustomerEmail,
                PhoneNumber = order.PhoneNumber,
                OrderDate = order.OrderDate,
                Status = order.Status,
                TotalAmount = order.TotalAmount,
                Country = order.ShippingAddress.Country,
                City = order.ShippingAddress.City,
                Street = order.ShippingAddress.Street,
                Items = order.Items.Select(item => new OrderItemViewModel
                {
                    ProductID = item.ProductID,
                    ProductName = item.ProductName,
                    UnitPrice = item.UnitPrice,
                    Quantity = item.Quantity
                }).ToList()
            };
        }

        public async Task<bool> ConfirmOrderAsync(Guid OrderID)
        {
            var order = await _unitOfWork.GetRepository<Order, Guid>().GetByIDAsync(OrderID);
            if (order is null) return false;

            order.Status = OrderStatus.Confirmed;
            _unitOfWork.GetRepository<Order, Guid>().Update(order);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> CancelOrderAsync(Guid OrderID)
        {
            var order = await _unitOfWork.GetRepository<Order, Guid>().GetByIDAsync(OrderID);
            if (order is null) return false;

            order.Status = OrderStatus.Cancelled;
            _unitOfWork.GetRepository<Order, Guid>().Update(order);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }
        public async Task<bool> DelieverOrderAsync(Guid OrderID)
        {
            var order = await _unitOfWork.GetRepository<Order, Guid>().GetByIDAsync(OrderID);
            if (order is null) return false;

            order.Status = OrderStatus.Delievered;
            _unitOfWork.GetRepository<Order, Guid>().Update(order);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }
        #region Helpers
        private static string GetRandomNumber()
        {
            return string.Concat(Enumerable.Range(0, 10).Select(_ => Random.Shared.Next(0, 10).ToString()));
        }
        private async Task<string> GenerateOrderNumber()
        {
            var order = _unitOfWork.GetRepository<Order, Guid>();
            string orderNumber;

            do
            {
                orderNumber = GetRandomNumber();
            } while (await order.ExistsAsync(o => o.OrderNumber == orderNumber));

            return orderNumber;
        }
        #endregion
    }
}
