using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceDL.Entities
{
    public class OrderItem : BaseEntity<int>
    {
        public string ProductName { get; set; } = default!;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal SubTotal => UnitPrice * Quantity;

        #region Product
        public int ProductID { get; set; }
        public Product Product { get; set; } = default!;
        #endregion

        #region Order
        public Guid OrderID { get; set; }
        public Order Order { get; set; } = default!;
        #endregion
    }
}
