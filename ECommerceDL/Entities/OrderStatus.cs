using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceDL.Entities
{
    public enum OrderStatus
    {
        Pending = 0,
        Confirmed,
        Shipped,
        Delievered,
        Cancelled
    }
}
