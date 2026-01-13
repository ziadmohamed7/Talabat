using Microsoft.AspNetCore.Identity;
using Talabat.Core.Entities;

namespace Talabat.Repository.Identity;

public static class AppIdentityDbContextSeed
{
    public async static Task UsersSeedAsync(UserManager<AppUSer> userManager)
    {
        if (!userManager.Users.Any())
        {
            var user = new AppUSer()
            {
                DisplayName = "ziad mohamed",
                UserName = "ziad.mohamed",
                Email = "ziad.mohamed@gmail.com",
                PhoneNumber = "01010635662",
            };
            await userManager.CreateAsync(user, "Pa$$w0rd");
        }
    }
}