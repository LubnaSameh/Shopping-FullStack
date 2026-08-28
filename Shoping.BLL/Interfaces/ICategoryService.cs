using Shoping.BLL.DTOs;

namespace Shoping.BLL.Interfaces;

public interface ICategoryService
{
    Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync();
    Task<IEnumerable<CategoryDto>> GetFeaturedCategoriesAsync();
    Task<CategoryDto?> GetCategoryByIdAsync(int id);
    Task<int> CreateCategoryAsync(CategoryDto categoryDto);
    Task<bool> UpdateCategoryAsync(CategoryDto categoryDto);
    Task<bool> DeleteCategoryAsync(int id);
}
