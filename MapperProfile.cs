using AutoMapper;
using OnlineShop.Dtos.Requests;
using OnlineShop.Dtos.Responses;
using OnlineShop.Models;

namespace OnlineShop
{
    public class MapperProfile : Profile
    {
        public MapperProfile()
        {
            //mapping requestDtos to models
            CreateMap<AddCategoryRequest, Category>().ForMember(dest => dest.Id, opt => opt.Ignore());
            CreateMap<UpdateCategoryRequest, Category>()
                    .ForMember(dest => dest.Id, opt => opt.Ignore())
                    .ForAllMembers(options => options.Condition((src, dest, srcMember) =>
                        srcMember != null));

            // Add Product
            CreateMap<AddProductRequest, Product>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreateAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdateDate, opt => opt.Ignore())
                .ForMember(dest => dest.Available, opt => opt.Ignore())
                .ForMember(dest => dest.Category, opt => opt.Ignore())
                .ForMember(dest => dest.Favorites, opt => opt.Ignore());

            // Update Product
            CreateMap<UpdateProductRequest, Product>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreateAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdateDate, opt => opt.Ignore())
                .ForMember(dest => dest.Available, opt => opt.Ignore())
                .ForMember(dest => dest.Category, opt => opt.Ignore())
                .ForMember(dest => dest.Favorites, opt => opt.Ignore())
                .ForAllMembers(options =>
                    options.Condition((src, dest, srcMember) => srcMember != null));

            //
            CreateMap<Category, CategoryResponse>();
            CreateMap<Product, ProductResponse>();
            CreateMap<User, AdminUserResponse>();
            CreateMap<Image, ImageResponse>();



        }
    }
}