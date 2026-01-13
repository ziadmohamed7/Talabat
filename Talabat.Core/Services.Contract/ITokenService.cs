using Talabat.Core.Entities;

namespace Talabat.Core.Services.Contract
{
    public interface ITokenService
    {
        Task<string> CreateTokenAsync(AppUSer user);
    }
}
