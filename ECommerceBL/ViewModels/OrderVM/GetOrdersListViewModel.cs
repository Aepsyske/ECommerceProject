using ECommerceDL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceBL.ViewModels.OrderVM
{
    public record GetOrdersListViewModel
    {
        public Guid ID { get; init; }
        public string OrderNumber { get; init; } = default!;
        public string CustomerEmail { get; init; } = default!;
        public DateTime OrderDate { get; init; }
        public OrderStatus Status { get; init; }
        public decimal TotalAmount { get; init; }
        public int TotalItems { get; init; } // Total count of items in the order
    }
}
