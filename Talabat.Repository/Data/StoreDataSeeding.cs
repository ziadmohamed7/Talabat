using System.Runtime.InteropServices.ComTypes;
using System.Text.Json;
using Talabat.Core.Entities;

namespace Talabat.Repository.Data;

public static class StoreDataSeeding
{
    public static async Task SeedAsc(StoreContext dbContext)
    {
        if (!dbContext.ProductBrands.Any())
        {
            var brandsData =await File.ReadAllTextAsync(
            
                "../Talabat.Repository/Data/DataSeed/brands.json"
            );
            var brands = JsonSerializer.Deserialize<List<ProductBrand>>(brandsData);
            if (brands?.Count() > 0)
            {
               await dbContext.ProductBrands.AddRangeAsync(brands);
                // foreach (var brand in brands)
                // {
                //     dbContext.ProductBrands.Add(brand);
                // }
                await dbContext.SaveChangesAsync();
            }
        }

        if (!dbContext.ProductCategories.Any())
        {
            var categoriesData =await File.ReadAllTextAsync(

                "../Talabat.Repository/Data/DataSeed/categories.json"
            );
            var categories = JsonSerializer.Deserialize<List<ProductCategory>>(categoriesData);

            if (categories?.Count()>0)
            {
                foreach (var category in categories)
                {
                    await dbContext.ProductCategories.AddAsync(category);
                }
                await dbContext.SaveChangesAsync();
            }
        }

        if (!dbContext.Products.Any())
        {
            var productsData = await File.ReadAllTextAsync("../Talabat.Repository/Data/DataSeed/products.json");

            var products = JsonSerializer.Deserialize<List<Product>>(productsData);

            if (products?.Count()>0)
            {
                foreach (var product in products)
                {
                    await dbContext.Products.AddAsync(product);
                }
                await dbContext.SaveChangesAsync();
            }
        }
    }
}