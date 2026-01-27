using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Talabat.Core.Entities;
using Talabat.Core.Entities.OrderAggregate;

namespace Talabat.Repository.Identity;

public class AppIdentityDbContext : IdentityDbContext<AppUSer>
{
    public AppIdentityDbContext(DbContextOptions<AppIdentityDbContext> options) 
          :base(options)
    {
        
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<Address>().ToTable(name: "Addresses");
        
        // Configure the relationship between AppUSer and Address
        builder.Entity<AppUSer>()
            .HasOne(u => u.Address)
            .WithOne(a => a.AppUser)
            .HasForeignKey<Address>(a => a.AppUserId);
        
        base.OnModelCreating(builder);
    }
}