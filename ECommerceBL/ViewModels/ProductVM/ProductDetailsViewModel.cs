using System;
using System.Collections.Generic;

namespace ECommerceBL.ViewModels.ProductVM
{
    public record ProductDetailsViewModel
    {
        public int ID { get; init; }
        public string Name { get; init; } = default!;
        public string? Description { get; init; }
        public decimal Price { get; init; }

        public string CategoryName { get; init; } = default!;

        public bool IsActive { get; init; }
        public int Quantity { get; init; }

        public string? PictureURL { get; init; }

        //public IEnumerable<ProductsViewModel> RelatedProducts { get; init; } = new List<ProductsViewModel>();
    }
}