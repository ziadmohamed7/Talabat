using Microsoft.AspNetCore.Identity;
using Talabat.Core.Entities.OrderAggregate;

namespace Talabat.Core.Entities;

public class AppUSer : IdentityUser
{
    public string DisplayName { get; set; }

    public Address Address { get; set; }
}
