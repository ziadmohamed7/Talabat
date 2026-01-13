using AutoMapper;
using Talabat.Core.Entities;

namespace Talabat.Dtos.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<Product, ProductToReturnDto>()
            .ForMember(d => d.Brand, o => o.MapFrom(s => s.Brand.Name))
            .ForMember(d => d.Category, o => o.MapFrom(s => s.Category.Name))
            .ForMember(d=>d.PictureUrl , o=>o.MapFrom<ProductUrlResolve>());


        CreateMap<CustomerBasketDto , CustomerBasket>();
        CreateMap<BasketItemDto, BasketItem>();


    }
}