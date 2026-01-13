using System.Drawing;
using AutoMapper;
using Talabat.Core.Entities;

namespace Talabat.Dtos.Profiles;

public class ProductUrlResolve : IValueResolver<Product , ProductToReturnDto , string>
{
    private readonly IConfiguration _configuration;

    public ProductUrlResolve(IConfiguration configuration)
    {
        _configuration = configuration;
    }
    public string Resolve(Product source, ProductToReturnDto destination, string destMember, ResolutionContext context)
    {
        if (!string.IsNullOrEmpty(source.PictureUrl))
        {
            return $"{_configuration["ApiBaseUrl"]}/{source.PictureUrl}";
        }

        return string.Empty;
    }
}