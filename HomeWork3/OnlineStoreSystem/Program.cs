
using OnlineStoreSystem.Interfaces;
using OnlineStoreSystem.Entity;

namespace OnlineStoreSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            //    List<Product> products = new List<Product>();

            //    // افزودن محصولات
            //    Electronic laptop = new Electronic("Laptop", 5000, 24);
            //    Clothing tshirt = new Clothing("T-Shirt", 50, "L", "Cotton");

            //    products.Add(laptop);
            //    products.Add(tshirt);

            //    // اعمال تخفیف روی محصولات قابل تخفیف
            //    foreach (var product in products)
            //    {
            //        if (product is IDiscountable discountable)
            //        {
            //            discountable.ApplyDiscount(10); 
            //        }
            //    }

            //    // نمایش جزئیات محصولات
            //    foreach (var product in products)
            //    {
            //        Console.WriteLine(product.GetProductDetails());
            //    }
            //}

            List<Product> products = new List<Product>();
            bool running = true;

            Console.WriteLine("=== Online Store Management System ===");

            while (running)
            {
                Console.WriteLine("\nChoose an option:");
                Console.WriteLine("1. Add Electronic Product");
                Console.WriteLine("2. Add Clothing Product");
                Console.WriteLine("3. Show All Products");
                Console.WriteLine("4. Exit");
                Console.Write("Your choice: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Enter product name: ");
                        string eName = Console.ReadLine();

                        Console.Write("Enter price: ");
                        decimal ePrice = decimal.Parse(Console.ReadLine());

                        Console.Write("Enter warranty period (months): ");
                        int warranty = int.Parse(Console.ReadLine());

                        Electronic electronic = new Electronic(eName, ePrice, warranty);

                        Console.Write("Apply discount? (y/n): ");
                        if (Console.ReadLine().ToLower() == "y")
                        {
                            Console.Write("Enter discount percentage: ");
                            decimal discount = decimal.Parse(Console.ReadLine());
                            electronic.ApplyDiscount(discount);
                        }

                        products.Add(electronic);
                        Console.WriteLine("Electronic product added successfully!");
                        break;

                    case "2":
                        Console.Write("Enter product name: ");
                        string cName = Console.ReadLine();

                        Console.Write("Enter price: ");
                        decimal cPrice = decimal.Parse(Console.ReadLine());

                        Console.Write("Enter size: ");
                        string size = Console.ReadLine();

                        Console.Write("Enter material: ");
                        string material = Console.ReadLine();

                        Clothing clothing = new Clothing(cName, cPrice, size, material);
                        products.Add(clothing);
                        Console.WriteLine("Clothing product added successfully!");
                        break;

                    case "3":
                        Console.WriteLine("\n=== Product List ===");
                        foreach (var product in products)
                        {
                            Console.WriteLine(product.GetProductDetails());
                        }
                        break;

                    case "4":
                        running = false;
                        Console.WriteLine("Exiting system...");
                        break;

                    default:
                        Console.WriteLine("Invalid choice, try again.");
                        break;
                }
            }

        }
    }
}
