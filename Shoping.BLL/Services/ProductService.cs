using Microsoft.EntityFrameworkCore;
using Shoping.BLL.DTOs;
using Shoping.BLL.Interfaces;
using Shoping.DAL.Entities;
using Shoping.DAL.Repositories;

namespace Shoping.BLL.Services;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;

    public ProductService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<PagedResult<ProductDto>> GetFilteredProductsAsync(ProductFilterDto filter)
    {
        var products = await _unitOfWork.Products.GetAllAsync(
            includeProperties: "Category,Reviews",
            orderBy: q => q.OrderByDescending(p => p.CreatedAt)
        );

        var query = products.AsQueryable();

        // Search Term
        if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
        {
            var term = filter.SearchTerm.Trim().ToLower();
            query = query.Where(p => p.Name.ToLower().Contains(term) ||
                                     (p.Description != null && p.Description.ToLower().Contains(term)) ||
                                     (p.SKU != null && p.SKU.ToLower().Contains(term)));
        }

        // Category
        if (filter.CategoryId.HasValue && filter.CategoryId.Value > 0)
        {
            query = query.Where(p => p.CategoryId == filter.CategoryId.Value);
        }

        // Price range
        if (filter.MinPrice.HasValue)
        {
            query = query.Where(p => p.EffectivePrice >= filter.MinPrice.Value);
        }
        if (filter.MaxPrice.HasValue)
        {
            query = query.Where(p => p.EffectivePrice <= filter.MaxPrice.Value);
        }

        // In Stock Only
        if (filter.InStockOnly.HasValue && filter.InStockOnly.Value)
        {
            query = query.Where(p => p.StockQuantity > 0);
        }

        // Sort By
        query = filter.SortBy?.ToLower() switch
        {
            "price_asc" => query.OrderBy(p => p.EffectivePrice),
            "price_desc" => query.OrderByDescending(p => p.EffectivePrice),
            "rating" => query.OrderByDescending(p => p.AverageRating),
            "name" => query.OrderBy(p => p.Name),
            _ => query.OrderByDescending(p => p.CreatedAt)
        };

        var totalItems = query.Count();
        var pageNumber = filter.Page < 1 ? 1 : filter.Page;
        var pageSize = filter.PageSize < 1 ? 12 : filter.PageSize;

        var items = query.Skip((pageNumber - 1) * pageSize)
                         .Take(pageSize)
                         .Select(p => MapToDto(p))
                         .ToList();

        return new PagedResult<ProductDto>
        {
            Items = items,
            TotalItems = totalItems,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
    }

    public async Task<IEnumerable<ProductDto>> GetFeaturedProductsAsync(int count = 8)
    {
        var products = await _unitOfWork.Products.GetAllAsync(
            filter: p => p.IsFeatured,
            orderBy: q => q.OrderByDescending(p => p.CreatedAt),
            includeProperties: "Category,Reviews"
        );

        return products.Take(count).Select(MapToDto);
    }

    public async Task<IEnumerable<ProductDto>> GetTrendingProductsAsync(int count = 8)
    {
        var products = await _unitOfWork.Products.GetAllAsync(
            filter: p => p.IsTrending,
            orderBy: q => q.OrderByDescending(p => p.CreatedAt),
            includeProperties: "Category,Reviews"
        );

        return products.Take(count).Select(MapToDto);
    }

    public async Task<IEnumerable<ProductDto>> GetRelatedProductsAsync(int categoryId, int currentProductId, int count = 4)
    {
        var products = await _unitOfWork.Products.GetAllAsync(
            filter: p => p.CategoryId == categoryId && p.Id != currentProductId,
            orderBy: q => q.OrderByDescending(p => p.CreatedAt),
            includeProperties: "Category,Reviews"
        );

        return products.Take(count).Select(MapToDto);
    }

    public async Task<ProductDto?> GetProductByIdAsync(int id)
    {
        var product = await _unitOfWork.Products.GetFirstOrDefaultAsync(
            filter: p => p.Id == id,
            includeProperties: "Category,Reviews"
        );

        return product != null ? MapToDto(product) : null;
    }

    public async Task<ProductCreateEditDto?> GetProductForEditAsync(int id)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id);
        if (product == null) return null;

        return new ProductCreateEditDto
        {
            Id = product.Id,
            Name = product.Name,
            ShortDescription = product.ShortDescription,
            Description = product.Description,
            Price = product.Price,
            DiscountPrice = product.DiscountPrice,
            StockQuantity = product.StockQuantity,
            SKU = product.SKU,
            ImageUrl = product.ImageUrl,
            IsFeatured = product.IsFeatured,
            IsTrending = product.IsTrending,
            CategoryId = product.CategoryId
        };
    }

    public async Task<int> CreateProductAsync(ProductCreateEditDto model)
    {
        var product = new Product
        {
            Name = model.Name,
            ShortDescription = model.ShortDescription,
            Description = model.Description,
            Price = model.Price,
            DiscountPrice = model.DiscountPrice,
            StockQuantity = model.StockQuantity,
            SKU = string.IsNullOrWhiteSpace(model.SKU) ? "PRD-" + Guid.NewGuid().ToString("N")[..6].ToUpper() : model.SKU,
            ImageUrl = model.ImageUrl,
            IsFeatured = model.IsFeatured,
            IsTrending = model.IsTrending,
            CategoryId = model.CategoryId,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.Products.AddAsync(product);
        await _unitOfWork.CompleteAsync();
        return product.Id;
    }

    public async Task<bool> UpdateProductAsync(ProductCreateEditDto model)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(model.Id);
        if (product == null) return false;

        product.Name = model.Name;
        product.ShortDescription = model.ShortDescription;
        product.Description = model.Description;
        product.Price = model.Price;
        product.DiscountPrice = model.DiscountPrice;
        product.StockQuantity = model.StockQuantity;
        product.SKU = model.SKU;
        if (!string.IsNullOrWhiteSpace(model.ImageUrl))
        {
            product.ImageUrl = model.ImageUrl;
        }
        product.IsFeatured = model.IsFeatured;
        product.IsTrending = model.IsTrending;
        product.CategoryId = model.CategoryId;
        product.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Products.Update(product);
        return await _unitOfWork.CompleteAsync() > 0;
    }

    public async Task<bool> DeleteProductAsync(int id)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id);
        if (product == null) return false;

        _unitOfWork.Products.Remove(product);
        return await _unitOfWork.CompleteAsync() > 0;
    }

    public async Task<bool> AddReviewAsync(ReviewDto reviewDto)
    {
        var review = new Review
        {
            ProductId = reviewDto.ProductId,
            UserId = reviewDto.UserId,
            ReviewerName = string.IsNullOrWhiteSpace(reviewDto.ReviewerName) ? "Verified Customer" : reviewDto.ReviewerName,
            Rating = reviewDto.Rating,
            Comment = reviewDto.Comment,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.Reviews.AddAsync(review);
        return await _unitOfWork.CompleteAsync() > 0;
    }

    private static ProductDto MapToDto(Product p)
    {
        return new ProductDto
        {
            Id = p.Id,
            Name = p.Name,
            ShortDescription = p.ShortDescription,
            Description = p.Description,
            Price = p.Price,
            DiscountPrice = p.DiscountPrice,
            EffectivePrice = p.EffectivePrice,
            StockQuantity = p.StockQuantity,
            SKU = p.SKU,
            ImageUrl = p.ImageUrl,
            IsFeatured = p.IsFeatured,
            IsTrending = p.IsTrending,
            IsAvailable = p.IsAvailable,
            CategoryId = p.CategoryId,
            CategoryName = p.Category?.Name ?? "Uncategorized",
            AverageRating = p.AverageRating,
            ReviewsCount = p.Reviews?.Count ?? 0,
            CreatedAt = p.CreatedAt,
            Reviews = p.Reviews?.Select(r => new ReviewDto
            {
                Id = r.Id,
                ProductId = r.ProductId,
                UserId = r.UserId,
                ReviewerName = r.ReviewerName,
                Rating = r.Rating,
                Comment = r.Comment ?? string.Empty,
                CreatedAt = r.CreatedAt
            }).OrderByDescending(r => r.CreatedAt).ToList() ?? new List<ReviewDto>()
        };
    }
}
