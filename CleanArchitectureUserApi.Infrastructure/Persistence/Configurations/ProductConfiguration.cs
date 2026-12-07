using CleanArchitectureUserApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CleanArchitectureUserApi.Infrastructure.Persistence.Configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable("Products");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name).IsRequired().HasMaxLength(150);

            builder.Property(x => x.Description).IsRequired().HasMaxLength(1000);

            builder.Property(x => x.Brand).IsRequired().HasMaxLength(100);

            builder.Property(x => x.Model).IsRequired().HasMaxLength(100);

            builder.Property(x => x.Price).HasColumnType("decimal(18,2)");

            builder.Property(x => x.Stock).IsRequired();

            builder.HasOne(x => x.Category).WithMany().HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict); 

            builder.Property(x => x.CategoryId).IsRequired();

            builder.Property(x => x.ImageUrl1).HasMaxLength(250);

            builder.Property(x => x.ImageUrl2).HasMaxLength(250);

            builder.Property(x => x.ImageUrl3).HasMaxLength(250);
        }
    }
}
