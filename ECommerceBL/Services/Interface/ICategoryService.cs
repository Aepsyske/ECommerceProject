using ECommerceBL.ViewModels.CategoryVM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceBL.Services.Interface
{
    public interface ICategoryService
    {
        Task<IEnumerable<GetCategoriesViewModel>> GetCategoriesAsync();
        Task<GetCategoriesViewModel> GetCategoryAsync(int ID);
        Task<bool> AddCategoryAsync(AddCategoryViewModel model);
        Task<bool> UpdateCategoryAsync(int ID, UpdateCategoryViewModel model);
        Task<bool> DeleteCategoryAsync(int ID);
        Task<UpdateCategoryViewModel?> GetCategoryToUpdateAsync(int ID);
    }
}
