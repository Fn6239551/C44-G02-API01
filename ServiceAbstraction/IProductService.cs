using Shared;
using Shared.DTOS;
using Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbstraction
{
    public interface IProductService
    {
        Task<IEnumerable<BrandDto>> GetAllBrandsAsync();
        Task<PaginateResult<ProductDto>> GetAllProductsAsync(ProductQueryParams queryParams);
        Task<IEnumerable<TypeDto>> GetAllTypesAsync();
        Task<ProductDto?> GetProductByIdAsync(int Id);

    }
}
