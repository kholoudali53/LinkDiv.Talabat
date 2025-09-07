using LinkDev.Talabat.Infrastructure.Presistence.Data;
using System.Text.Json;

namespace LinkDev.Talabat.Infrastructure.Persistence.Data
{
    public class StoreDbContextSeed
    {
        public static async Task SeedAsync(StoreDbContext context)
        {

            var basePath = AppDomain.CurrentDomain.BaseDirectory;
            var seedDataPath = Path.Combine(basePath, "..", "..", "..", "..",
                "LinkDev.Talabat.Infrastructure.Persistence", "Data", "DataSeeds");

            // 1- Brands
            if (!context.ProductBrands.Any())
            {
                var brandsPath = Path.Combine(seedDataPath, "brands.json");
                if (File.Exists(brandsPath))
                {
                    var brandsData = await File.ReadAllTextAsync(brandsPath);
                    var brands = JsonSerializer.Deserialize<List<ProductBrand>>(brandsData);

                    if (brands?.Count > 0)
                    {
                        await context.ProductBrands.AddRangeAsync(brands);
                        await context.SaveChangesAsync();
                    }
                }
            }

            // 2- Categories
            if (!context.ProductCategories.Any())
            {
                var categoriesPath = Path.Combine(seedDataPath, "categories.json");
                if (File.Exists(categoriesPath))
                {
                    var categoriesData = await File.ReadAllTextAsync(categoriesPath);
                    var categories = JsonSerializer.Deserialize<List<ProductCategory>>(categoriesData);

                    if (categories?.Count > 0)
                    {
                        await context.ProductCategories.AddRangeAsync(categories);
                        await context.SaveChangesAsync();
                    }
                }
            }

            // 3- Products
            if (!context.Products.Any())
            {
                var productsPath = Path.Combine(seedDataPath, "products.json");
                if (File.Exists(productsPath))
                {
                    var productsData = await File.ReadAllTextAsync(productsPath);
                    var products = JsonSerializer.Deserialize<List<Product>>(productsData);

                    if (products?.Count > 0)
                    {
                        await context.Products.AddRangeAsync(products);
                        await context.SaveChangesAsync();
                    }
                }
            }


        }
    }
}
