using Shoping.BLL.DTOs;
using Shoping.BLL.Interfaces;
using Shoping.DAL.Entities;
using Shoping.DAL.Repositories;

namespace Shoping.BLL.Services;

public class CategoryService : ICategoryService
{
    private readonly IUnitOfWork _unitOfWork;

    public CategoryService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync()
    {
        var categories = await _unitOfWork.Categories.GetAllAsync(includeProperties: "Products");
        return categories.Select(c => new CategoryDto
        {
            Id = c.Id,
            Name = c.Name,
            Description = c.Description,
            ImageUrl = c.ImageUrl,
            IconClass = c.IconClass,
            IsFeatured = c.IsFeatured,
            ProductsCount = c.Products?.Count ?? 0
        });
    }

    public async Task<IEnumerable<CategoryDto>> GetFeaturedCategoriesAsync()
    {
        var categories = await _unitOfWork.Categories.GetAllAsync(
            filter: c => c.IsFeatured,
            includeProperties: "Products"
        );

        return categories.Select(c => new CategoryDto
        {
            Id = c.Id,
            Name = c.Name,
            Description = c.Description,
            ImageUrl = c.ImageUrl,
            IconClass = c.IconClass,
            IsFeatured = c.IsFeatured,
            ProductsCount = c.Products?.Count ?? 0
        });
    }

    public async Task<CategoryDto?> GetCategoryByIdAsync(int id)
    {
        var category = await _unitOfWork.Categories.GetFirstOrDefaultAsync(
            filter: c => c.Id == id,
            includeProperties: "Products"
        );

        if (category == null) return null;

        return new CategoryDto
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description,
            ImageUrl = category.ImageUrl,
            IconClass = category.IconClass,
            IsFeatured = category.IsFeatured,
            ProductsCount = category.Products?.Count ?? 0
        };
    }

    public async Task<int> CreateCategoryAsync(CategoryDto categoryDto)
    {
        var category = new Category
        {
            Name = categoryDto.Name,
            Description = categoryDto.Description,
            ImageUrl = categoryDto.ImageUrl,
            IconClass = string.IsNullOrWhiteSpace(categoryDto.IconClass) ? "bi-tags" : categoryDto.IconClass,
            IsFeatured = categoryDto.IsFeatured,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.Categories.AddAsync(category);
        await _unitOfWork.CompleteAsync();
        return category.Id;
    }

    public async Task<bool> UpdateCategoryAsync(CategoryDto categoryDto)
    {
        var category = await _unitOfWork.Categories.GetByIdAsync(categoryDto.Id);
        if (category == null) return false;

        category.Name = categoryDto.Name;
        category.Description = categoryDto.Description;
        if (!string.IsNullOrWhiteSpace(categoryDto.ImageUrl))
        {
            category.ImageUrl = categoryDto.ImageUrl;
        }
        category.IconClass = categoryDto.IconClass;
        category.IsFeatured = categoryDto.IsFeatured;

        _unitOfWork.Categories.Update(category);
        return await _unitOfWork.CompleteAsync() > 0;
    }

    public async Task<bool> DeleteCategoryAsync(int id)
    {
        var category = await _unitOfWork.Categories.GetByIdAsync(id);
        if (category == null) return false;

        _unitOfWork.Categories.Remove(category);
        return await _unitOfWork.CompleteAsync() > 0;
    }
}
