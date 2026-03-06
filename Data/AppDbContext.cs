using Microsoft.EntityFrameworkCore;
using ShopProject.Entities;

namespace ShopProject.Data;

public class AppDbContext : DbContext {
    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }

 protected override void OnConfiguring(DbContextOptionsBuilder options) 
{
    
    options.UseSqlServer("Server=localhost,1433;Database=ShopDB_V2;User ID=sa;Password=StrongPassword123!;Encrypt=True;TrustServerCertificate=True;Connection Timeout=30;");
}
}