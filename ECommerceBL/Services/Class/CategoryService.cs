using AutoMapper;
using ECommerceBL.Services.Interface;
using ECommerceBL.ViewModels.CategoryVM;
using ECommerceDL.Entities;
using ECommerceDL.Repositories.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceBL.Services.Class
{
    public class CategoryService : ICategoryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CategoryService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<bool> AddCategoryAsync(AddCategoryViewModel model)
        {
            var category = _mapper.Map<Category>(model);

            try
            {
                await _unitOfWork.GetRepository<Category, int>().AddAsync(category);
                await _unitOfWork.SaveChangesAsync();
                return true;
            }catch(Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<bool> DeleteCategoryAsync(int ID)
        {
            var category = await _unitOfWork.GetRepository<Category, int>().GetByIDAsync(ID, c => c.Products);
            if (category is null) return false;
            if (await HasProduct(ID)) throw new Exception("Can't Delete Categories That Has Products!");
            _unitOfWork.GetRepository<Category, int>().Remove(category);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<GetCategoriesViewModel>> GetCategoriesAsync()
        {
            var categories = await _unitOfWork.GetRepository<Category, int>().GetAllAsync();
            return _mapper.Map<IEnumerable<GetCategoriesViewModel>>(categories);
        }
        public async Task<GetCategoriesViewModel> GetCategoryAsync(int ID)
        {
            var categories = await _unitOfWork.GetRepository<Category, int>().GetByIDAsync(ID);
            return _mapper.Map<GetCategoriesViewModel>(categories);
        }

        public async Task<UpdateCategoryViewModel?> GetCategoryToUpdateAsync(int ID)
        {
            var category = await _unitOfWork.GetRepository<Category, int>().GetByIDAsync(ID);
            if (category is null) throw new Exception("Couldn't Retrieve Category!");

            return _mapper.Map<UpdateCategoryViewModel>(category);
        }

        public async Task<bool> UpdateCategoryAsync(int ID, UpdateCategoryViewModel model)
        {
            var category = await _unitOfWork.GetRepository<Category, int>().GetByIDAsync(ID);
            if (category is null) return false;

            _mapper.Map(model, category);
            try
            {
                _unitOfWork.GetRepository<Category, int>().Update(category);
                await _unitOfWork.SaveChangesAsync();
                return true;
            }catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        #region Helpers
        private async Task<bool> HasProduct(int ID)
        {
            return await _unitOfWork.GetRepository<Product, int>().ExistsAsync(p => p.CategoryID == ID);
        }
        #endregion
    }
}