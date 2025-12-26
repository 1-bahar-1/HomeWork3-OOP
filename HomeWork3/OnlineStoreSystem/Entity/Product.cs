

namespace OnlineStoreSystem.Entity
{
    public  class Product
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public Product(string name, decimal price)
        {
            Name = name;
            Price = price;
        }

        public virtual string GetProductDetails()
        {
            return $"Name: {Name}, Price: {Price:C}";
        }

    }
}
