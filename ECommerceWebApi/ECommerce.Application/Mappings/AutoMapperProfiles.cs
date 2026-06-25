using AutoMapper;
using ECommerce.Application.Common;
using ECommerce.Application.Dto;
using ECommerce.Application.DTOs.Cart;
using ECommerce.Application.DTOs.Category;
using ECommerce.Application.DTOs.Order;
using ECommerce.Application.DTOs.Product;
using ECommerce.Application.DTOs.Shipment;

namespace ECommerce.Appliaction.Mappings
{
    public class AutoMapperProfiles : Profile
    {
        public AutoMapperProfiles()
        {
            CreateMap<Category, CategoryDto>().ReverseMap();
            CreateMap<CreateCategoryDto, Category>().ReverseMap();
            CreateMap<UpdateCategoryDto, Category>().ReverseMap();

            CreateMap<Product, ProductDto>().ReverseMap();
            CreateMap<CreateProductDto, Product>().ReverseMap();
            CreateMap<UpdateProductDto, Product>().ReverseMap();

            CreateMap<ProductQueryRequest, PaginationFilteringSortingProductQueryParameters>();

            CreateMap<Cart, CartDto>();
            CreateMap<CartItem, CartItemDto>();

            CreateMap<Order, OrderDto>();
            CreateMap<OrderItem, OrderItemDto>();

            CreateMap<Payment, PaymentDto>();
            CreateMap<Shipment, ShipmentDto>();

            CreateMap<CreatePaymentDto, Payment>();
            CreateMap<CreateShipmentDto, Shipment>();
        }
    }
}
