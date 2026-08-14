using AutoMapper;
using payyadevara.DTO;

namespace payyadevara.Models;

public class ProjectProfile : Profile
{
    public ProjectProfile()
    {
        CreateMap<RegisterDTO, Users>();
        CreateMap<Products, ProductDTO>()
            .ForMember(destination => destination.CategoryName,
                options => options.MapFrom(source => source.Category == null
                    ? string.Empty
                    : source.Category.CategoryName));
        CreateMap<CartItems, CartItemDTO>()
            .ForMember(destination => destination.ProductName,
                options => options.MapFrom(source => source.Product == null
                    ? string.Empty
                    : source.Product.ProductName))
            .ForMember(destination => destination.UnitPrice,
                options => options.MapFrom(source => source.Product == null
                    ? 0
                    : source.Product.Price))
            .ForMember(destination => destination.Subtotal,
                options => options.MapFrom(source => source.Product == null
                    ? 0
                    : source.Product.Price * source.Quantity));
        CreateMap<OrderDetails, OrderDetailDTO>()
            .ForMember(destination => destination.ProductName,
                options => options.MapFrom(source => source.Product == null
                    ? string.Empty
                    : source.Product.ProductName))
            .ForMember(destination => destination.Subtotal,
                options => options.MapFrom(source => source.Price * source.Quantity));
        CreateMap<Orders, OrderDTO>()
            .ForMember(destination => destination.TotalAmount,
                options => options.MapFrom(source =>
                    source.OrderDetails.Sum(detail => detail.Price * detail.Quantity)));
    }
}
