using AutoMapper;
using Domain.Entities.ProductModule;
using Microsoft.Extensions.Configuration;
using Shared.DTOS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class PictureUrlResolver(IConfiguration _configurations) : IValueResolver<Product, ProductDto, string>
    {
        //Map [product ==> productResultDto]

        public string Resolve(Product source, ProductDto destination, string destMember, ResolutionContext context)
        {
            if (string.IsNullOrEmpty(source.PictureUrl)) return string.Empty;
            return $"{_configurations.GetSection("URLS")["BaseUrl"]}{source.PictureUrl}";
            //baseUrl/images/products/chicken.png
        }
    }
}
