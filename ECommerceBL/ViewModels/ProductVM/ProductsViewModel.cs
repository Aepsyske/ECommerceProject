using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceBL.ViewModels.ProductVM
{
    public record ProductsViewModel
    {
        public int ID { get; init; }
        public string Name { get; init; } = default!;
        public string PictureURL { get; init; } = default!;
        public decimal Price { get; init; }
        public bool IsActive { get; init; }
        public string CategoryName { get; init; } = default!;
    }
}
