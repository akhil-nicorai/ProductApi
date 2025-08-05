using Microsoft.EntityFrameworkCore;
using ProductApi.Models;

namespace ProductApi.Data
{
    public class ProductDbContext : DbContext
    {
        public ProductDbContext(DbContextOptions<ProductDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }// ✅ Add Products DbSet for CRUD operations
        public DbSet<User> Users { get; set; }// ✅ Add Users DbSet for authentication
    }
}
