using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceBL.ViewModels.CategoryVM
{
    public record AddCategoryViewModel
    {
        [Required(ErrorMessage = "Name Is Required!")]
        [MaxLength(50)]
        public string Name { get; init; } = default!;
        [MaxLength(2000)]
        public string? Description { get; init; }
    }
}
