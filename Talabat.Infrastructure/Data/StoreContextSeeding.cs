using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using System.Text.Json;
using Talabat.Domain.Entities;

namespace Talabat.Infrastructure.Data
{
    public class StoreContextSeeding
    {
        public static async Task SeedingAsync(StoreContext context,ILoggerFactory loggerFactory)
        {
            try
            {
                if (!context.ProductBrands.Any()) { 
                var brand_data = File.ReadAllText("../Talabat.Infrastructure/Data/SeedData/brands.json");
                var Brands = JsonSerializer.Deserialize<List<ProductBrand>>(brand_data);
                foreach (var item in Brands)
                {
                    context.Add(item);
                }
                await context.SaveChangesAsync();
                }

                if (!context.ProductTypes.Any()) { 
                var product_types = File.ReadAllText("../Talabat.Infrastructure/Data/SeedData/types.json");
                var Types = JsonSerializer.Deserialize<List<ProductType>>(product_types);
                foreach (var item in Types )
                {
                    context.Add(item);
                }
                await context.SaveChangesAsync();
                }

                if (!context.Products.Any()) { 
                var product = File.ReadAllText("../Talabat.Infrastructure/Data/SeedData/products.json");
                var Productss = JsonSerializer.Deserialize<List<Product>>(product);
                foreach (var item in Productss )
                {
                    context.Add(item);
                }
                await context.SaveChangesAsync();
                }
            }
            catch(Exception ex) 
            {
                var logger= loggerFactory.CreateLogger<StoreContextSeeding>();
                logger.LogError(ex,ex.Message);

            }
          

        }
    }
}
