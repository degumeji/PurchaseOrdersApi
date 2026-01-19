using AutoMapper;
using PurchaseOrders.Api.DTOs;
using PurchaseOrders.Api.DTOs.Orders;
using PurchaseOrders.Api.Entities;

namespace PurchaseOrders.Api.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<ProductCreateDto, Product>();
        CreateMap<CustomerCreateDto, Customer>();
            
        CreateMap<OrderItem, OrderItemResponseDto>();            
        CreateMap<Order, OrderResponseDto>()
            .ForMember(
                dest => dest.Items,
                opt => opt.MapFrom(src => src.Items)
            );
    }
}
