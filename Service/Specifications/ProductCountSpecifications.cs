using Domain.Entities.ProductModule;
using Shared;

namespace Service.Specifications
{
    public class ProductCountSpecifications(ProductQueryParams queryParams):BaseSpecification<Product,int>
        (p => (!queryParams.BrandId.HasValue || p.BrandId == queryParams.BrandId)
            && (!queryParams.TypeId.HasValue || p.TypeId == queryParams.TypeId)
            && (string.IsNullOrWhiteSpace(queryParams.SearchValue) || p.Name.Contains(queryParams.SearchValue.ToLower()))
        )
    {
        
    }
}