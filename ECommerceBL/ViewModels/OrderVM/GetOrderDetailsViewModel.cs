using ECommerceDL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceBL.ViewModels.OrderVM
{
    public record GetOrderViewModel
    {
        public Guid ID { get; init; }
        public string OrderNumber { get; init; } = default!;
        public string CustomerEmail { get; init; } = default!;
        public string PhoneNumber { get; init; } = default!;
        public DateTime OrderDate { get; init; }
        public OrderStatus Status { get; init; }
        public decimal TotalAmount { get; init; }

        // Shipping Address Details
        public string Country { get; init; } = default!;
        public string City { get; init; } = default!;
        public string Street { get; init; } = default!;

        // Order Items List
        public List<OrderItemViewModel> Items { get; init; } = new();
    }
}
