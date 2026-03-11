using System;
using ShopProject.Services;

var shop = new Shop();

shop.AddCategory("Electronics"); 

shop.AddProduct("Smartphone", "Flagship", 800, 10, 1);
shop.AddProduct("Laptop", "Linux workstation", 1500, 0, 1);

var cat = shop.GetCategoryByProductId(1);
Console.WriteLine($"Product #1 Category: {cat?.Name}");

var products = shop.GetProductsByCategoryId(1);
Console.WriteLine($"Products in category #1: {products.Count}");