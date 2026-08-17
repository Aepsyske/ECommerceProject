using ECommerceDL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceDL.Repositories.Interface
{
    public interface IBasketRepository
    {
        Task<CustomerBasket?> GetBasketAsync(string ID);
        Task<CustomerBasket> ManageBasketAsync(CustomerBasket basket, TimeSpan timetolive = default);
        Task<bool> DeleteBasketAsync(string ID);
    }
}
