using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.ProductModule
{
    public class Product:BaseEntity<int>
    {
        public string Name { get; set; }=string.Empty;
        public string Description { get; set; } = string.Empty;
        public string PictureUrl { get; set; } = string.Empty;
        public decimal Price { get; set; }
        #region ProductType
        public ProductType ProductType { get; set; } = null!;
        public int TypeId { get; set; }
        #endregion
        #region ProductBrand
        public ProductBrand ProductBrand { get; set; } = null!;
        public int BrandId { get; set; } 
        #endregion
    }
}
