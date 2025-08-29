using Microsoft.EntityFrameworkCore;
using EcommerceRazor.Models;

namespace EcommerceRazor.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Product> Products => Set<Product>();
}
