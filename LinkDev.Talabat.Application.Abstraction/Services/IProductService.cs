using LinkDev.Talabat.Application.Abstraction.Dtos;

namespace LinkDev.Talabat.Application.Abstraction.Services
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetAllProductsAsync { get; set; }

        Task<ProductDto> GetProductAsync { get; set; }

        Task<IEnumerable<ProductBrandDto>> GetAllBrandsAsync { get; set; }

        Task<IEnumerable<ProductCategoryDto>> GetAllCategoriesAsync { get; set; }
    }
}
