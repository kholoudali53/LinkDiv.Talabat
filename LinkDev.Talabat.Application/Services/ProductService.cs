
using LinkDev.Talabat.Application.Abstraction.Dtos;
using LinkDev.Talabat.Application.Abstraction.Services;

namespace LinkDev.Talabat.Application.Services
{
    public class ProductService : IProductService
    {
        public Task<IEnumerable<ProductDto>> GetAllProductsAsync { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public Task<ProductDto> GetProductAsync { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public Task<IEnumerable<ProductBrandDto>> GetAllBrandsAsync { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public Task<IEnumerable<ProductCategoryDto>> GetAllCategoriesAsync { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
    }
}
