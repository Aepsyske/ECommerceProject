using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceDL.Entities
{
    public class Order : BaseEntity<Guid>
    {
        public string OrderNumber { get; set; } = default!;
        public string CustomerEmail { get; set; } = default!;
        public string PhoneNumber { get; set; } = default!;
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public decimal TotalAmount { get; set; }
        public Address ShippingAddress { get; set; } = default!;

        #region OrderItem
        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
        #endregion
    }
    [Owned]
    public class Address
    {
        public string Country { get; set; } = default!;
        public string City { get; set; } = default!;
        public string Street { get; set; } = default!;
    }
}
