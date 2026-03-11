using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using ShopProject.Entities;
using System.IO;

namespace ShopProject.Data;

public class AppDbContext : DbContext
{
    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        if (!options.IsConfigured)
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            options.UseSqlServer(config.GetConnectionString("MSSQLConnection"));
        }
    }
}