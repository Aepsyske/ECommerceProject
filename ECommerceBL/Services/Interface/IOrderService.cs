using ECommerceBL.ViewModels.OrderVM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceBL.Services.Interface
{
    public interface IOrderService
    {
        Task<IEnumerable<GetOrdersListViewModel>> GetAllOrdersAsync();
        Task<GetOrderViewModel?> GetOrderByIdAsync(Guid orderId);
        Task<bool> AddOrderAsync(string BasketID, AddOrderViewModel model);
        Task<bool> ConfirmOrderAsync(Guid OrderID);
        Task<bool> CancelOrderAsync(Guid OrderID);
        Task<bool> DelieverOrderAsync(Guid OrderID);
    }
}
