using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceBL.ViewModels.OrderVM
{
    public record OrderItemViewModel
    {
        public int ProductID { get; init; }
        public string ProductName { get; init; } = default!;
        public decimal UnitPrice { get; init; }
        public int Quantity { get; init; }
        public decimal SubTotal => UnitPrice * Quantity;
    }
}
