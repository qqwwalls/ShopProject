using System.Linq;
using ShopProject.Data;
using ShopProject.Entities;

namespace ShopProject.Services;

public class ProductService {
    private readonly AppDbContext _db = new();

    public void InitDb() => _db.Database.EnsureCreated();

    public void CreateProduct(string name, string desc, decimal price, int stock, int catId) {
        var product = new Product { 
            Name = name, Description = desc, Price = price, 
            StockQuantity = stock, CategoryId = catId 
        };
        _db.Products.Add(product);
        _db.SaveChanges();
    }

    public void UpdateName(int id, string newName) {
        var p = _db.Products.Find(id);
        if (p != null) {
            p.Name = newName;
            _db.SaveChanges();
        }
    }

    public void UpdateStock(int id, int qty) {
        var p = _db.Products.Find(id);
        if (p != null) {
            p.StockQuantity = qty;
            _db.SaveChanges();
        }
    }

    public void Delete(int id) {
        var p = _db.Products.Find(id);
        if (p != null) {
            _db.Products.Remove(p);
            _db.SaveChanges();
        }
    }

    public void ShowOutOfStock() {
        var list = _db.Products.Where(p => p.StockQuantity == 0).ToList();
        Console.WriteLine("\n Товари не в наявності ");
        foreach (var p in list) Console.WriteLine(p.Name);
    }

    public void ShowTop3() {
        var list = _db.Products.OrderByDescending(p => p.Price).Take(3).ToList();
        Console.WriteLine("\n ТОП-3 найдорожчих ");
        foreach (var p in list) Console.WriteLine($"{p.Name}: {p.Price} грн");
    }
}