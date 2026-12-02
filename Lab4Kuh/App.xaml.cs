using Lab4Kuh.Model;
using Lab4Kuh.Model.Entities;
using System.Linq;
using System.Windows;

namespace Lab4Kuh
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            using (var db = new AppDbContext())
            {
                if (!db.Categories.Any())
                {
                    var cat = new Category { Id = 1, Name = "Общестроительные материалы" };
                    var name = new ProductName { Id = 1, Name = "Цемент" };
                    var man = new Manufacturer { Id = 1, Name = "М500" };
                    var sup = new Supplier { Id = 1, Name = "М500" };   
                        
                    db.Products.Add(new ProductEntity
                    {
                        Id = 1,
                        Article = "PMEZMH",
                        Description = "Цемент Евроцемент М500 Д0 ЦЕМ I 42,5 50 кг",
                        Price = 440,
                        Count = 34,
                        Discount = 8,
                        Category = cat,
                        ProductName = name,
                        Manufacturer = man,
                        Supplier = sup
                    });

                    db.SaveChanges();
                }
            }
        }
    }
}
