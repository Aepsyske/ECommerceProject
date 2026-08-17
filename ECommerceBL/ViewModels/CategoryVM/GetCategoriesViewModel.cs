using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceBL.ViewModels.CategoryVM
{
    public record GetCategoriesViewModel
    {
        public int ID { get; init; }
        public string Name { get; init; } = default!;
        public string? Description { get; init; } 
    }
}
