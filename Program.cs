using ShopProject.Services;
using ShopProject.Data;
using ShopProject.Entities;
using System.Linq;

var service = new ProductService();
service.InitDb();

using (var db = new AppDbContext()) {
    if (!db.Categories.Any()) {
        db.Categories.Add(new Category { Name = "Електроніка" });
        db.SaveChanges();
    }
}

service.CreateProduct("Steam Deck", "Linux Console", 25000, 10, 1);
service.CreateProduct("Arch PC", "Custom Rig", 60000, 0, 1);
service.CreateProduct("GPU RTX 5090", "Future", 120000, 1, 1);
service.CreateProduct("Monitor", "4K OLED", 35000, 5, 1);

service.UpdateName(1, "Steam Deck OLED");
service.UpdateStock(4, 15);

service.ShowOutOfStock();
service.ShowTop3();