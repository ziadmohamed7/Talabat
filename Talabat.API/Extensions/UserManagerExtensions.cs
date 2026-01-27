using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Talabat.Core.Entities;

namespace Talabat.Extentions;

public static class UserManagerExtensions
{
    public static async Task<AppUSer> FindUserWithAddressAsync(this UserManager<AppUSer> userManager, ClaimsPrincipal user)
    {
        var email = user.FindFirstValue(ClaimTypes.Email);

        return await userManager.Users.Include(u => u.Address).SingleOrDefaultAsync(u => u.Email == email);
    }
}
