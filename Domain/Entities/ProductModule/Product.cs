using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.ProductModule
{
    public class Product:BaseEntity<int>
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string PictureUrl { get; set; }
        public decimal Price { get; set; }
        #region ProductType
        public ProductType ProductType { get; set; }
        public int TypeId { get; set; } 
        #endregion
        #region ProductBrand
        public ProductBrand ProductBrand { get; set; }
        public int BrandId { get; set; } 
        #endregion
    }
}
