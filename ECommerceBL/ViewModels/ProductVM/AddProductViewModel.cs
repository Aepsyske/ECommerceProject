using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceBL.ViewModels.ProductVM
{
    public record AddProductViewModel
    {
        [Required(ErrorMessage = "Name Is Required!")]
        [MaxLength(100)]
        public string Name { get; init; } = default!;
        [MaxLength(2000)]
        public string? Description { get; init; }
        [Range(0.01, double.MaxValue, ErrorMessage = "Price Must Be Greater Than 0!")]
        public decimal Price { get; init; }
        public int Quantity { get; init; }
        [Required(ErrorMessage = "Category Is Required!")]
        public int CategoryID { get; init; }
        public IFormFile? PictureURL { get; init; }
    }
}
