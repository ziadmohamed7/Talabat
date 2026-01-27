using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Talabat.Core.Entities.OrderAggregate;

namespace Talabat.Repository.Data.Config
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            // Note: ShipToAddress is NOT configured as owned entity because Address 
            // is a standalone entity with its own identity and relationship to AppUser.
            // The Order stores a copy/snapshot of the address at the time of order.
            // If you want to store address as a value object, consider creating a separate
            // ShippingAddress value object class.

            // Configure relationship with OrderItems
            builder.HasMany(o => o.OrderItems)
                   .WithOne()
                   .OnDelete(DeleteBehavior.Cascade);

            // Configure relationship with DeliveryMethod
            builder.HasOne(o => o.DeliveryMethod)
                   .WithMany()
                   .OnDelete(DeleteBehavior.Restrict);

            // Configure decimal precision for Subtotal
            builder.Property(o => o.Subtotal)
                   .HasColumnType("decimal(18,2)");

            // Configure required properties
            builder.Property(o => o.BuyerEmail)
                   .IsRequired()
                   .HasMaxLength(256);

            builder.Property(o => o.PaymentIntentId)
                   .HasMaxLength(100);

            // Configure enum
            builder.Property(o => o.Status)
                   .HasConversion<string>();
            
            // Ignore ShipToAddress navigation property since Address is a separate entity
            // managed in the Identity context
            builder.Ignore(o => o.ShipToAddress);
        }
    }
}
