using AutoMapper;
using Domain.Entities.BasketModule;
using Domain.Entities.ProductModule;
using Shared.DTOS;
using Shared.DTOS.BasketDTOS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class MappingProfiles:Profile
    {
        public MappingProfiles()
        {
            CreateMap<Product, ProductDto>()
                .ForMember(dist=>dist.BrandName,options=>options.MapFrom(src=>src.ProductBrand.Name))
                .ForMember(dist => dist.TypeName, options => options.MapFrom(src => src.ProductType.Name)); ;
            //-------------------------------------
            CreateMap<ProductType, TypeDto>();
            CreateMap<ProductBrand, BrandDto>();

            #region Basket

            CreateMap<CustomerBasket, BasketDTO>().ReverseMap();
            CreateMap<BasketItem, BasketItemDTO>().ReverseMap();
            #endregion
        }
    }
}
