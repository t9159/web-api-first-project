using AutoMapper;
using DTOs;
using Entities;
using Services;
namespace WebAPI
{
    public class Mapping:Profile
    {
        public Mapping()
        {
            CreateMap<Category, CategoryDTO>().ReverseMap();
            CreateMap<UserRequestDTO, User>().ReverseMap();
            CreateMap<User, UserResponseDTO>().ReverseMap();
            CreateMap<LoginUserRequestDTO, LoginUser>().ReverseMap();
            CreateMap<Product, ProductDTO>().ForCtorParam("CategoryName", opt => opt.MapFrom(src => src.Category.CategoryName)).ReverseMap();
            CreateMap<Order, OrderResponseDTO>().ReverseMap() ;
            CreateMap<OrderItemRequestDTO, OrderItem>().ReverseMap();
            CreateMap<OrderItem, OrderItemResponseDTO>().ForCtorParam("ProductName", opt => opt.MapFrom(src => src.Product.ProductName)).ReverseMap();
            CreateMap<OrderRequestDTO,Order >().ReverseMap();

        }
    }
}
