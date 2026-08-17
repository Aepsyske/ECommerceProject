using ECommerceBL.ViewModels;
using ECommerceBL.ViewModels.ProductVM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceBL.Services.Interface
{
    public interface IProductService
    {
        Task<PaginatedList<ProductsViewModel>> GetProductsAsync(int pageIndex = 1, int pageSize = 8);
        Task<IEnumerable<ProductsViewModel>> GetProductsByCategoryAsync(int CategoryID);
        Task<ProductDetailsViewModel?> GetProductAsync(int ID);
        Task<bool> DeleteProductAsync(int ID);
        Task<bool> UpdateProductAsync(int ID, UpdateProductViewModel updateProduct);
        Task<bool> AddProductAsync(AddProductViewModel addProduct);
        Task<UpdateProductViewModel?> GetProductToUpdateAsync(int ID);
    }
}
