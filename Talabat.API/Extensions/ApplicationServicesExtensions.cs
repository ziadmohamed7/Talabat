using Microsoft.AspNetCore.Mvc;
using Talabat.Core.Entities.OrderAggregate;
using Talabat.Core.Repository.Contract;
using Talabat.Core.Services.Contract;
using Talabat.Dtos.Profiles;
using Talabat.Errors;
using Talabat.Repository;
using Talabat.Service;

namespace Talabat.Extentions;

public static class ApplicationServicesExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection service)
    {
        // when anyone implement interface of anytype<>  generate object of anytype<> ==> when has more than model 
        service.AddScoped(typeof(IGenericRepository<>) ,typeof(GenericRepository<>) );
        service.AddScoped<IUnitOfWork, UnitOfWork>();
        service.AddScoped<ITokenService, TokenService>();
        service.AddScoped<IOrderService, OrderService>();

        service.AddScoped(typeof(IBasketRepository), typeof(BasketRepository));
        // builder.Services.AddAutoMapper(M => M.AddProfile(new MappingProfiles()));
        service.AddAutoMapper(typeof(ProductUrlResolve));

        service.Configure<ApiBehaviorOptions>(options =>
        {
            options.InvalidModelStateResponseFactory = (actionContext) =>
            {
                var errors = actionContext.ModelState.Where(p => p.Value.Errors.Count() > 0)
                    .SelectMany(p => p.Value.Errors)
                    .Select(p => p.ErrorMessage)
                    .ToArray();

                var validationErrorResponse = new ApiValidationErrorResponse()
                {
                    Errors = errors
                };

                return new  BadRequestObjectResult(validationErrorResponse);
            };
        });

        return service;
    }

    public static IServiceCollection SwiggerMiddlewares(this IServiceCollection service)
    {    
        
        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        service.AddEndpointsApiExplorer();
        service.AddSwaggerGen();


        return service;
    }
}