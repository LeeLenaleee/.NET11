using Microsoft.EntityFrameworkCore;

namespace Dotnet11.Entities;

public class DemoDbContext : DbContext
{
    public DemoDbContext(DbContextOptions<DemoDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<User> Users => Set<User>();

    public virtual DbSet<Order> Orders => Set<Order>();

    public virtual DbSet<Car> Cars => Set<Car>();
}
