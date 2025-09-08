using LinkDev.Talabat.Domain.Contracts;
using LinkDev.Talabat.Infrastructure.Presistence.Data;
using System.Text.Json;

namespace LinkDev.Talabat.Infrastructure.Persistence.Data
{
    public class StoreDbContextInitialize : IStoreDbContextInitialize
    {
        private readonly StoreDbContext _context;

        public StoreDbContextInitialize(StoreDbContext context)
        {
            _context = context;
        }
        public async Task UpdateDbAsync()
        {
            var pendingMigrations = _context.Database.GetPendingMigrations();

            if (pendingMigrations.Any())
                await _context.Database.MigrateAsync();

            await StoreDbContextSeed.SeedAsync(_context);
        }

        public async Task SeedAsync()
        {
            var basePath = AppDomain.CurrentDomain.BaseDirectory;
            var seedDataPath = Path.Combine(basePath, "..", "..", "..", "..",
                "LinkDev.Talabat.Infrastructure.Persistence", "Data", "DataSeeds");

            // 1- Brands
            if (!_context.ProductBrands.Any())
            {
                var brandsPath = Path.Combine(seedDataPath, "brands.json");
                if (File.Exists(brandsPath))
                {
                    var brandsData = await File.ReadAllTextAsync(brandsPath);
                    var brands = JsonSerializer.Deserialize<List<ProductBrand>>(brandsData);

                    if (brands?.Count > 0)
                    {
                        await _context.ProductBrands.AddRangeAsync(brands);
                        await _context.SaveChangesAsync();
                    }
                }
            }

            // 2- Categories
            if (!_context.ProductCategories.Any())
            {
                var categoriesPath = Path.Combine(seedDataPath, "categories.json");
                if (File.Exists(categoriesPath))
                {
                    var categoriesData = await File.ReadAllTextAsync(categoriesPath);
                    var categories = JsonSerializer.Deserialize<List<ProductCategory>>(categoriesData);

                    if (categories?.Count > 0)
                    {
                        await _context.ProductCategories.AddRangeAsync(categories);
                        await _context.SaveChangesAsync();
                    }
                }
            }

            // 3- Products
            if (!_context.Products.Any())
            {
                var productsPath = Path.Combine(seedDataPath, "products.json");
                if (File.Exists(productsPath))
                {
                    var productsData = await File.ReadAllTextAsync(productsPath);
                    var products = JsonSerializer.Deserialize<List<Product>>(productsData);

                    if (products?.Count > 0)
                    {
                        await _context.Products.AddRangeAsync(products);
                        await _context.SaveChangesAsync();
                    }
                }
            }
        }

        
    }
}
