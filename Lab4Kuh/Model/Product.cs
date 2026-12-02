namespace Lab4Kuh.Model
{
    namespace WpfApp.Models
    {
        public class Product
        {
            public int Id { get; set; }
            public string Category { get; set; } = "";
            public string Article { get; set; } = "";
            public string ProductName { get; set; } = "";
            public string Description { get; set; } = "";
            public string Unit { get; set; } = "шт.";
            public string Manufacturer { get; set; } = "";
            public string Supplier { get; set; } = "";
            public string ImagePath { get; set; } = "";
            public decimal Price { get; set; }
            public double StockCount { get; set; }
            public double Discount { get; set; }
            public int CategoryId { get; set; }
            public int ProductNameId { get; set; }
            public int ManufacturerId { get; set; }
            public int SupplierId { get; set; }
            public string RowColor
            {
                get
                {
                    if (Discount > 20)
                    {
                        return "#C8A2C8";
                    }

                    return "Transparent";
                }
            }
        }
    }
}
