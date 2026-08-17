using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceDL.Entities
{
    public class Product : BaseEntity<int>
    {
        public string Name { get; set; } = default!;
        public string? Description { get; set; }
        public string? PictureURL { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public bool IsActive
        {
            get
            {
                if(Quantity > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            set { }
        }

        #region Category
        public int CategoryID { get; set; }
        public Category Category { get; set; } = default!;
        #endregion
    }
}
