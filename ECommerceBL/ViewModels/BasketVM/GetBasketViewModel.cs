using ECommerceDL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceBL.ViewModels.BasketVM
{
    public record GetBasketViewModel
    {
        public string ID { get; init; } = default!;
        public List<BasketViewModel> BasketItems { get; init; } = new();

        public decimal GrandPrice => BasketItems.Sum(b => b.TotalPrice);
    }
}
