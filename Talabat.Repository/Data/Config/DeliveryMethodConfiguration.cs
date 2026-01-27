using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Talabat.Core.Entities.OrderAggregate;

namespace Talabat.Repository.Data.Config
{
    public class DeliveryMethodConfiguration : IEntityTypeConfiguration<DeliveryMethod>
    {
        public void Configure(EntityTypeBuilder<DeliveryMethod> builder)
        {
            // Configure decimal precision for Cost
            builder.Property(dm => dm.Cost)
                   .HasColumnType("decimal(18,2)")
                   .IsRequired();

            // Configure required properties
            builder.Property(dm => dm.ShortName)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.Property(dm => dm.Description)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(dm => dm.DeliveryTime)
                   .IsRequired()
                   .HasMaxLength(50);
        }
    }
}
