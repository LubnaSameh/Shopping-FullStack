using Shoping.DAL.Entities;

namespace Shoping.DAL.Repositories;

public interface IUnitOfWork : IDisposable
{
    IGenericRepository<Product> Products { get; }
    IGenericRepository<Category> Categories { get; }
    IGenericRepository<Order> Orders { get; }
    IGenericRepository<OrderItem> OrderItems { get; }
    IGenericRepository<CartItem> CartItems { get; }
    IGenericRepository<Review> Reviews { get; }

    Task<int> CompleteAsync();
}
