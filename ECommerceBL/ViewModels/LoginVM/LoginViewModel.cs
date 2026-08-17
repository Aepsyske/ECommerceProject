using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceBL.ViewModels.LoginVM
{
    public record LoginViewModel
    {
        [Required(ErrorMessage = "Email Address Is Required!")]
        [EmailAddress]
        public string Email { get; init; } = default!;
        [Required(ErrorMessage = "Password Is Required!")]
        [DataType(DataType.Password)]
        public string Password { get; init; } = default!;
        public bool RememberMe { get; init; } = false;
    }
}
