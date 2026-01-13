

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;
using Talabat.Core.Entities;
using Talabat.Extensions;
using Talabat.Extentions;
using Talabat.Middlewares;

using Talabat.Repository.Data;
using Talabat.Repository.Identity;

namespace Talabat
{
    class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            #region Configure Service

            // Add services to the container.
            // allow [ dependency injection ] for web Apis 
            builder.Services.AddControllers();
            builder.Services.SwiggerMiddlewares();
            // DI
            builder.Services.AddDbContext<StoreContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            builder.Services.AddSingleton<IConnectionMultiplexer>((ServiceProvider) =>
            {
                var connect = builder.Configuration.GetConnectionString("Redis");
                return ConnectionMultiplexer.Connect(connect);
                
            });

            builder.Services.AddDbContext<AppIdentityDbContext>(optionBuilder =>
            {
                optionBuilder.UseSqlServer(builder.Configuration.GetConnectionString("AppIdentityConnection"));
            });
            
            builder.Services.AddApplicationServices();

            builder.Services.AddIdentity<AppUSer, IdentityRole>().AddEntityFrameworkStores<AppIdentityDbContext>();
           
            #endregion

            var app = builder.Build();
            
            #region Create dbContext explicity and make update to dataBase 
            
            // use using to make diposit to obj after finished 
            await  app.ApplyMigrationsAsync();
            
            #endregion
            
            #region Configure Ketrel Middleware

            app.UseMiddleware<ExceptionMiddleware>();
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            
            app.UseStatusCodePagesWithReExecute("/errors/{0}");
            // when http req come redirect it to be https
            app.UseHttpsRedirection();
            app.UseStaticFiles();
            // map using route in controller
            app.MapControllers();

            #endregion

            app.Run();
        }
        
    }
}

