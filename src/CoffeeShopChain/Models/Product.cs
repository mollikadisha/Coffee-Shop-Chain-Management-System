namespace CoffeeShopChain.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        public int ShopId { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public int MinStock { get; set; }
        public string Description { get; set; }
        public string ImagePath { get; set; }

        public Product()
        {
        }

        public Product(int productId, int shopId, string name, string category, decimal price, int stock, int minStock, string description, string imagePath)
        {
            ProductId = productId;
            ShopId = shopId;
            Name = name;
            Category = category;
            Price = price;
            Stock = stock;
            MinStock = minStock;
            Description = description;
            ImagePath = imagePath;
        }
    }
}
