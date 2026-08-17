using AutoMapper;
using AutoMapper.QueryableExtensions;
using ECommerceBL.Services.Interface;
using ECommerceBL.ViewModels;
using ECommerceBL.ViewModels.ProductVM;
using ECommerceDL.Entities;
using ECommerceDL.Repositories.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore.Metadata;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceBL.Services.Class
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IAttachmentService _attachmentService;

        public ProductService(IUnitOfWork unitOfWork, IMapper mapper, IAttachmentService attachmentService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _attachmentService = attachmentService;
        }
        public async Task<bool> AddProductAsync(AddProductViewModel addProduct)
        {
            var product = _mapper.Map<Product>(addProduct);
      
            string? photo = null;

            if (addProduct.PictureURL is not null)
                photo = _attachmentService.Upload("Products", addProduct.PictureURL);

            product.PictureURL = photo;

            try
            {
                await _unitOfWork.GetRepository<Product, int>().AddAsync(product);
                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            catch
            {
                if (photo is not null)
                    _attachmentService.Delete(photo, "Products");
                throw;
            }
        }

        public async Task<bool> DeleteProductAsync(int ID)
        {
            var product = await _unitOfWork.GetRepository<Product, int>().GetByIDAsync(ID);
            if (product is null) throw new Exception("Couldn't Retrieve Product!");

            _unitOfWork.GetRepository<Product, int>().Remove(product);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<ProductDetailsViewModel?> GetProductAsync(int ID)
        {
            var product = await _unitOfWork.GetRepository<Product, int>().GetByIDAsync(ID, p => p.Category);
            if (product is null) return null;
            return _mapper.Map<ProductDetailsViewModel>(product);
        }

        public async Task<PaginatedList<ProductsViewModel>> GetProductsAsync(int pageIndex = 1, int pageSize = 4)
        {
            var query = _unitOfWork.GetRepository<Product, int>()
                .GetQueryable()
                .OrderBy(p => p.Name)
                .ProjectTo<ProductsViewModel>(_mapper.ConfigurationProvider);

            return await PaginatedList<ProductsViewModel>.CreateAsync(query, pageIndex, pageSize);
        }

        public async Task<IEnumerable<ProductsViewModel>> GetProductsByCategoryAsync(int CategoryID)
        {
            var product = await _unitOfWork.GetRepository<Product, int>().GetAllAsync(p => p.CategoryID == CategoryID, p => p.Category);
            return _mapper.Map<IEnumerable<ProductsViewModel>>(product);
        }

        public async Task<UpdateProductViewModel?> GetProductToUpdateAsync(int ID)
        {
            var product = await _unitOfWork.GetRepository<Product, int>().GetByIDAsync(ID);
            if (product is null) throw new Exception("Couldn't Retrieve Product!");
            return _mapper.Map<UpdateProductViewModel>(product);
        }

        public async Task<bool> UpdateProductAsync(int ID, UpdateProductViewModel updateProduct)
        {
            var product = await _unitOfWork.GetRepository<Product, int>().GetByIDAsync(ID);
            if (product is null) throw new Exception("Couldn't Retrieve Product!");

            _mapper.Map(updateProduct, product);
            if (updateProduct.PictureURL != null)
            {
                var photo = _attachmentService.Upload("Products", updateProduct.PictureURL);
                if (string.IsNullOrEmpty(photo)) return false;

                // Delete old photo (optional but recommended)
                if (!string.IsNullOrEmpty(product.PictureURL))
                {
                    _attachmentService.Delete(product.PictureURL, "Products");
                }

                product.PictureURL = photo;
            }
            _unitOfWork.GetRepository<Product, int>().Update(product);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
