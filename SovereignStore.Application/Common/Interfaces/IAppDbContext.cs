using Microsoft.EntityFrameworkCore;
using SovereignStore.Domain.Entities;

namespace SovereignStore.Application.Common.Interfaces;

public interface IAppDbContext
{
    DbSet<Product> Products { get; }
    DbSet<Category> Categories { get; }
    DbSet<Order> Orders { get; }
    DbSet<OrderItem> OrderItems { get; }
    DbSet<User> Users {  get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
