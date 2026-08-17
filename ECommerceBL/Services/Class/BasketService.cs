using ECommerceBL.Services.Interface;
using ECommerceBL.ViewModels.BasketVM;
using ECommerceDL.Entities;
using ECommerceDL.Repositories.Class;
using ECommerceDL.Repositories.Interface;

namespace ECommerceBL.Services.Class
{
    public class BasketService : IBasketService
    {
        private readonly IBasketRepository _basketRepository;
        private readonly IUnitOfWork _unitOfWork;

        public BasketService(IUnitOfWork unitOfWork, IBasketRepository basketRepository)
        {
            _basketRepository = basketRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<GetBasketViewModel?> GetBasketAsync(string ID)
        {
            var customerBasket = await _basketRepository.GetBasketAsync(ID);
            if (customerBasket is null) return null;

            // Map Entity -> ViewModel
            return new GetBasketViewModel
            {
                ID = customerBasket.ID,
                BasketItems = customerBasket.Items.Select(item => new BasketViewModel
                {
                    ProductID = item.ProductID,
                    ProductName = item.ProductName,
                    PictureUrl = item.PictureUrl,
                    Price = item.Price,
                    Quantity = item.Quantity
                }).ToList()
            };
        }

        //public async Task<bool> SaveBasketAsync(GetBasketViewModel model)
        //{
        //    // Map ViewModel -> Entity
        //    var customerBasket = new CustomerBasket
        //    {
        //        ID = model.ID,
        //        Items = model.BasketItems.Select(item => new BasketItem
        //        {
        //            ProductID = item.ProductID,
        //            ProductName = item.ProductName,
        //            PictureUrl = item.PictureUrl,
        //            Price = item.Price,
        //            Quantity = item.Quantity
        //        }).ToList()
        //    };

        //    var result = await _basketRepository.ManageBasketAsync(customerBasket);
        //    return result != null;
        //}

        public async Task<bool> ClearBasketAsync(string ID)
        {
            return await _basketRepository.DeleteBasketAsync(ID);
        }

        public async Task<bool> AddItemToBasketAsync(string basketId, int productId, int quantity = 1)
        {
            // 1. Fetch current basket from Redis (or initialize a new entity if empty)
            var basket = await _basketRepository.GetBasketAsync(basketId) ?? new CustomerBasket { ID = basketId };

            // 2. Fetch product from DB to ensure valid price and name
            var product = await _unitOfWork.GetRepository<Product, int>().GetByIDAsync(productId);
            if (product is null) return false;

            // 3. Check if product already exists in basket
            var item = basket.Items.FirstOrDefault(b => b.ProductID == productId);
            if (item is not null)
            {
                item.Quantity += quantity;
            }
            else
            {
                basket.Items.Add(new BasketItem
                {
                    ProductID = productId,
                    ProductName = product.Name,
                    PictureUrl = product.PictureURL!,
                    Price = product.Price,
                    Quantity = quantity
                });
            }

            // 4. Save updated basket entity to Redis
            var result = await _basketRepository.ManageBasketAsync(basket);
            return result != null;
        }

        public async Task<bool> RemoveItemFromBasketAsync(string basketId, int productId)
        {
            if (string.IsNullOrWhiteSpace(basketId)) return false;

            var customerBasket = await _basketRepository.GetBasketAsync(basketId);
            if (customerBasket == null) return false;

            // Filter out the line item
            var initialCount = customerBasket.Items.Count;
            customerBasket.Items = customerBasket.Items
                .Where(i => i.ProductID != productId)
                .ToList();

            // If no item was removed, avoid unnecessary Redis write
            if (customerBasket.Items.Count == initialCount) return true;

            await _basketRepository.ManageBasketAsync(customerBasket);
            return true;
        }
    }
}