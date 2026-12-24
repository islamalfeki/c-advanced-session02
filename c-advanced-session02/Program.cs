using System.Collections;
using System.Drawing;
using System.Reflection.Emit;
using System.Xml.Linq;

namespace c_advanced_session02
{
    internal class Program
    {
        static List<Product> catalog = new()
        {
            new Product { Id=1, Name="Laptop", Category="Electronics", Price=1200, Stock=10 },
            new Product { Id=2, Name="Phone", Category="Electronics", Price=800, Stock=25 },
            new Product { Id=3, Name="T-Shirt", Category="Clothing", Price=30, Stock=100 },
            new Product { Id=4, Name="Jeans", Category="Clothing", Price=60, Stock=50 },
            new Product { Id=5, Name="Chocolate", Category="Food", Price=5, Stock=200 },
            new Product { Id=6, Name="Coffee Beans", Category="Food", Price=15, Stock=80 },
            new Product { Id=7, Name="C# Book", Category="Books", Price=45, Stock=30 },
            new Product { Id=8, Name="Novel", Category="Books", Price=20, Stock=60 },
            new Product { Id=9, Name="Headphones", Category="Electronics", Price=150, Stock=40 },
            new Product { Id=10, Name="Jacket", Category="Clothing", Price=120, Stock=15 }
        };

        static List<Product> SearchProducuts (List<Product> products , Func<Product, bool> filter)
        {

            List<Product> result = new List<Product>();

            foreach(Product product in products)
            {
                if(filter(product))
                    result.Add(product);

            }
            return result;
        }
        static void PrintResult(string title, List<Product> list)
        {
            Console.WriteLine($"--- {title} ---");
            foreach (var p in list)
                Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})");
            Console.WriteLine();
        }

        static void PrintReport (List<Product> products , Action<Product> action)
        {
            foreach (Product product in products)
            {
                action(product);
            }
        }

        static List<string> TransformProducts (List<Product> products , Func<Product , string> transform )
        {
            List<string> result = new();
            foreach (var product in products)
            {
                result.Add(transform(product));
            }
            return result;
        }

        static List<Product> FilterProducts (List<Product> products , Predicate<Product> filter)
        {
            List<Product> result = new();
            foreach(var product in products)
            {
                if (filter(product))
                    result.Add(product);
            }
            return result;
        }

        static void Main(string[] args)
        {
            #region Smart Product Search 
            // 1. All Electronics products 
            //List<Product> Electronics = SearchProducuts(catalog , product => product.Category == "Electronics");
            //PrintResult("Electronics", Electronics);

            //// 2. Products cheaper than $50 
            //List<Product> CheaperThanFiftyDollars = SearchProducuts(catalog, product => product.Price < 50);
            //PrintResult("Under $50", CheaperThanFiftyDollars);

            //// 3. Products that are in stock (Stock > 0) 
            //List<Product> InStock = SearchProducuts(catalog, product => product.Stock > 0);
            //PrintResult("In Stock", InStock);

            //// 4. Clothing products under $100
            //List<Product> ClothingUnderHundredDollars 
            //    = SearchProducuts(catalog, product => product.Category == "Clothing" && product.Price < 100);
            //PrintResult("Clothing Under $100", ClothingUnderHundredDollars);

            // we used Func<> delegate because it refers to method that return a value not void 
            #endregion

            #region Custom Report Generator 


            // 3.1  Print Reports  
            // Scenario 1  Short Report: Print each product as Name - $Price 

            //Action<Product> shortReport = product => Console.WriteLine($"{product.Name} - {product.Price}");
            //Console.WriteLine("--- Short Report ---");
            //PrintReport(catalog, shortReport);
            //Console.WriteLine();

            //// Scenario 2  Detailed Report: Print each product as [Category] Name | Price: $X | Stock: Y

            //Action<Product> detailedReport
            //    = product
            //    => Console.WriteLine($"[{product.Category}] {product.Name} | Price: ${product.Price} | Stock: {product.Stock} ");
            //Console.WriteLine("--- Detailed Report ---");
            //PrintReport(catalog, detailedReport);

            // We used Action because Method is Void and Action delegate refers only to void Mehtods
            #endregion

            #region Transform Products

            // Scenario 3 Summary List: Transform each product into a string like "Laptop 
            //($1200)". Print all results.  
            //Console.WriteLine("--- Summary List ---");
            //var summary = TransformProducts(catalog, product => $"{product.Name} (${product.Price})");
            //foreach (var p in summary)
            //{
            //    Console.WriteLine(p);
            //}
            //Console.WriteLine();

            //// Scenario 4 Price Label: Transform each product into "Expensive!" if Price > 
            ////$100, or "Affordable" otherwise.Print each as Name: Label.

            //Console.WriteLine("--- Price Labels ---");
            //var labels
            //    = TransformProducts(catalog, product => product.Price > 100 ? "Expensive!" : "Affordable");
            //for (int i = 0; i < catalog.Count; i++)
            //    Console.WriteLine($"{catalog[i].Name}: {labels[i]}");


            // we used Func<> delegate because it refers to method that return a value not void 
            #endregion

            #region  Filter Products

            // Scenario 5  Low-Stock Alert: Find products with Stock < 20 and print an alert 
            //for each in the format: [LOW STOCK] Name: only X left! 



            Console.WriteLine("--- Low-Stock Alert ---");
            var LowStock = FilterProducts(catalog, product => product.Stock < 20);
            foreach (var p in LowStock)
            {
                Console.WriteLine($"[LOW STOCK] {p.Name}: only {p.Stock} left!");
            }

            // we used Predicate Delegate because it refers to a Method that takes one input and returns a bool
            #endregion

        }

    }
}
