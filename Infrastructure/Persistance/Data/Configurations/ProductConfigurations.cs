using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistance.Data.Configurations
{
    public class ProductConfigurations : IEntityTypeConfiguration<Domain.Entities.Product>
    {


        public void Configure(EntityTypeBuilder<Product> builder)
        {
            #region Product
            builder.Property(Product => Product.Price)
                .HasColumnType("decimal(18,3)");
            #endregion
            #region ProductBrand
            builder.HasOne(Product=>Product.ProductBrand)
                .WithMany()
                .HasForeignKey(Product=>Product.BrandId);

            #endregion
            #region ProductType
            builder.HasOne(Product => Product.ProductType)
              .WithMany()
              .HasForeignKey(Product => Product.TypeId);
            #endregion
        }
    }
}
