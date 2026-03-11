using Microsoft.EntityFrameworkCore;
using ShopProject.Data;
using ShopProject.Entities;
using System.Collections.Generic;
using System.Linq;

namespace ShopProject.Services;

public class Shop
{
    private readonly AppDbContext _db = new();

    public void AddCategory(string name)
    {
        _db.Categories.Add(new Category { Name = name });
        _db.SaveChanges();
    }

    public List<Category> GetCategories() => _db.Categories.ToList();

    public void AddProduct(string name, string desc, decimal price, int stock, int catId)
    {
        _db.Products.Add(new Product 
        { 
            Name = name, 
            Description = desc, 
            Price = price, 
            StockQuantity = stock, 
            CategoryId = catId 
        });
        _db.SaveChanges();
    }

    public void UpdateProduct(int id, string newName, decimal newPrice)
    {
        var p = _db.Products.Find(id);
        if (p != null)
        {
            p.Name = newName;
            p.Price = newPrice;
            _db.SaveChanges();
        }
    }

    public void DeleteProduct(int id)
    {
        var p = _db.Products.Find(id);
        if (p != null)
        {
            _db.Products.Remove(p);
            _db.SaveChanges();
        }
    }

    public Category? GetCategoryByProductId(int productId)
    {
        return _db.Products
            .Where(p => p.Id == productId)
            .Select(p => p.Category)
            .FirstOrDefault();
    }

    public List<Product> GetProductsByCategoryId(int categoryId)
    {
        return _db.Products
            .Where(p => p.CategoryId == categoryId)
            .ToList();
    }
}