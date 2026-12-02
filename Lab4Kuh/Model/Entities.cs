namespace Lab4Kuh.Model
{

    namespace Entities
    {
        public class Category
        {
            public int Id { get; set; }
            public string? Name { get; set; }
        }

        public class ProductName
        {
            public int Id { get; set; }
            public string? Name { get; set; }
        }

        public class Manufacturer
        {
            public int Id { get; set; }
            public string? Name { get; set; }
        }

        public class Supplier
        {
            public int Id { get; set; }
            public string? Name { get; set; }
        }
        public class ProductEntity
        {
            public int Id { get; set; }
            public string? Article { get; set; }
            public string? Description { get; set; }
            public string? Unit { get; set; }
            public double Price { get; set; }
            public double Count { get; set; }
            public double Discount { get; set; }
            public string? ImagePath { get; set; }

            public int CategoryId { get; set; }
            public Category? Category { get; set; }

            public int NameId { get; set; }
            public ProductName? ProductName { get; set; }

            public int ManufacturerId { get; set; }
            public Manufacturer? Manufacturer { get; set; }

            public int SupplierId { get; set; }
            public Supplier? Supplier { get; set; }
        }
    }
}
