using Shoping.BLL.DTOs;

namespace Shoping.BLL.Interfaces;

public interface IProductService
{
    Task<PagedResult<ProductDto>> GetFilteredProductsAsync(ProductFilterDto filter);
    Task<IEnumerable<ProductDto>> GetFeaturedProductsAsync(int count = 8);
    Task<IEnumerable<ProductDto>> GetTrendingProductsAsync(int count = 8);
    Task<IEnumerable<ProductDto>> GetRelatedProductsAsync(int categoryId, int currentProductId, int count = 4);
    Task<ProductDto?> GetProductByIdAsync(int id);
    Task<ProductCreateEditDto?> GetProductForEditAsync(int id);
    Task<int> CreateProductAsync(ProductCreateEditDto model);
    Task<bool> UpdateProductAsync(ProductCreateEditDto model);
    Task<bool> DeleteProductAsync(int id);
    Task<bool> AddReviewAsync(ReviewDto reviewDto);
}
