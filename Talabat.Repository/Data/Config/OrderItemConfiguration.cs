using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Talabat.Core.Entities.OrderAggregate;

namespace Talabat.Repository.Data.Config
{
    public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            // Configure owned entity for ItemOrdered (ProductItemOrdered)
            builder.OwnsOne(oi => oi.ItemOrdered, itemOrdered =>
            {
                itemOrdered.WithOwner();
                itemOrdered.Property(p => p.ProductItemId).IsRequired();
                itemOrdered.Property(p => p.ProductName).IsRequired().HasMaxLength(200);
                itemOrdered.Property(p => p.PictureUrl).IsRequired().HasMaxLength(500);
            });

            // Configure decimal precision for Price
            builder.Property(oi => oi.Price)
                   .HasColumnType("decimal(18,2)")
                   .IsRequired();

            // Configure Quantity
            builder.Property(oi => oi.Quantity)
                   .IsRequired();
        }
    }
}
