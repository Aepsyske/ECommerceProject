using System.ComponentModel.DataAnnotations;

namespace ECommerceBL.ViewModels.OrderVM
{
    public record AddOrderViewModel
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string CustomerEmail { get; init; } = default!;

        [Required(ErrorMessage = "Phone number is required")]
        [Phone(ErrorMessage = "Invalid phone number")]
        public string PhoneNumber { get; init; } = default!;

        [Required(ErrorMessage = "Country is required")]
        public string Country { get; init; } = default!;

        [Required(ErrorMessage = "City is required")]
        public string City { get; init; } = default!;

        [Required(ErrorMessage = "Street address is required")]
        public string Street { get; init; } = default!;
    }
}