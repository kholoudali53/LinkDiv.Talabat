
namespace LinkDev.Talabat.Application.Abstraction.Dtos
{
    public class ProductDto
    {
        public int id { get; set; }
        public required string Name { get; set; }
        public required string Description { get; set; }
        public string? ImageUrl { get; set; }
        public decimal? Price { get; set; }

        public int? CategoryId { get; set; }
        public string? Category { get; set; }

        public int? BrandId { get; set; }
        public string? Brand { get; set; }
    }
}
