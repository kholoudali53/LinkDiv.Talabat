namespace LinkDev.Talabat.Domain.Entities
{
    public class Product : BaseAuditableEntity<int>
    {
        public required string Name { get; set; }
        public required string Description { get; set; }
        public string? ImageUrl { get; set; }
        public decimal? Price { get; set; }

        public int? CategoryId { get; set; }
        public virtual ProductCategory? Category { get; set; }

        public int? BrandId { get; set; }
        public virtual ProductBrand? Brand { get; set; }
    }
}
