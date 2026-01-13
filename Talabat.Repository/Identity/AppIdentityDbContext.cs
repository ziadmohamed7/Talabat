using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Talabat.Core.Entities;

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
        
        base.OnModelCreating(builder);
    }
}