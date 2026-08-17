using ECommerceBL.ViewModels.BasketVM;

public interface IBasketService
{
    Task<GetBasketViewModel?> GetBasketAsync(string basketId);
    //Task<bool> SaveBasketAsync(GetBasketViewModel model);
    Task<bool> ClearBasketAsync(string basketId);
    Task<bool> RemoveItemFromBasketAsync(string basketID, int ProductID);

    // Add this method for the single-click add action
    Task<bool> AddItemToBasketAsync(string basketId, int productId, int quantity = 1);
}