using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceDL.Entities
{
    public class CustomerBasket
    {
        public string ID { get; set; } = default!;
        public ICollection<BasketItem> Items { get; set; } = [];
    }
}
