using AutoMapper;
using ECommerceBL.ViewModels.CategoryVM;
using ECommerceBL.ViewModels.ProductVM;
using ECommerceDL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceBL
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapProduct();
            MapCategory();
        }
        private void MapProduct()
        {
            CreateMap<AddProductViewModel, Product>()
                .ForMember(dest => dest.PictureURL, opt => opt.Ignore());

            CreateMap<UpdateProductViewModel, Product>()
                .ForMember(dest => dest.PictureURL, opt => opt.Ignore());

            CreateMap<Product, UpdateProductViewModel>()
                .ForMember(dest => dest.PictureURL, opt => opt.Ignore());

            CreateMap<Product, ProductDetailsViewModel>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name));

            CreateMap<Product, ProductsViewModel>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name));
        }
        private void MapCategory()
        {
            CreateMap<Category, GetCategoriesViewModel>();

            CreateMap<AddCategoryViewModel, Category>();

            CreateMap<Category, UpdateCategoryViewModel>().ReverseMap();
        }
    }
}
