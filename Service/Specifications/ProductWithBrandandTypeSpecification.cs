using Domain.Entities.ProductModule;
using Shared;
using Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Specifications
{
    public class ProductWithBrandandTypeSpecification:BaseSpecification<Product, int>
    {
        public ProductWithBrandandTypeSpecification(ProductQueryParams queryParams) : 
            base(p=>(!queryParams.BrandId.HasValue||p.BrandId==queryParams.BrandId)
            && (!queryParams.TypeId.HasValue || p.TypeId == queryParams.TypeId)
            && (string.IsNullOrWhiteSpace(queryParams.SearchValue)||p.Name.Contains(queryParams.SearchValue.ToLower())))
        {
            AddInclude(p => p.ProductBrand);
            AddInclude(p=>p.ProductType);
            #region sorting
            switch (queryParams.sortingOptions)
            {
                case  ProductSortingOptions.NameAsc:
                    AddOrderBy(p => p.Name);
                    break;
               case ProductSortingOptions.NameDesc:
                    AddOrderByDescending(p => p.Name);
                    break;
                case ProductSortingOptions.PriceAsc:
                    AddOrderBy(p=>p.Price);
                    break;
                case ProductSortingOptions.PriceDesc:
                    AddOrderByDescending(p=>p.Price);
                    break;
                default:
                    break;

            }

            #endregion
            ApplyPagination(queryParams.PageSize, queryParams.PageIndex);
        }
         
        //GetByID
        public ProductWithBrandandTypeSpecification(int id) : base(p => p.Id == id)
        {
            AddInclude(p => p.ProductBrand);
            AddInclude(p => p.ProductType);
        }

    }
}
