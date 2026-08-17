using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceDL.Entities
{
    public class Category : BaseEntity<int>
    {
        public string Name { get; set; } = default!;
        public string? Description { get; set; }

        #region Products
        public ICollection<Product> Products { get; set; } = new List<Product>();
        #endregion
    }
}
