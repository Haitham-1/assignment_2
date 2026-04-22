using System.Collections;
using System.Globalization;

namespace assignment_2
{
    internal class Program
    {
        static void Main(string[] args)
        { 
            List<product> ProductList = new List<product>
            {
                new product { ProductId = 1, ProductName = "Chai", Category = "Beverages", UnitPrice = 18, UnitsInStock = 39 },
                new product { ProductId = 2, ProductName = "Chang", Category = "Beverages", UnitPrice = 19, UnitsInStock = 17 },
                new product { ProductId = 3, ProductName = "Aniseed Syrup", Category = "Condiments", UnitPrice = 10, UnitsInStock = 13 },
                new product { ProductId = 4, ProductName = "Chef Anton's Cajun Seasoning", Category = "Condiments", UnitPrice = 22, UnitsInStock = 53 },
                new product { ProductId = 5, ProductName = "Ikura", Category = "Seafood", UnitPrice = 31, UnitsInStock = 0 }
            };
            var CustomerList = new List<Customer>
{
    new Customer
    {
        Name = "Ahmed",
        Country = "Egypt",
        Orders = new List<Order>
        {
            new Order { Id = 1, Total = 100 },
            new Order { Id = 2, Total = 150 }
        }
    },
    new Customer
    {
        Name = "Sara",
        Country = "Egypt",
        Orders = new List<Order>
        {
            new Order { Id = 3, Total = 200 }
        }
    },
    new Customer
    {
        Name = "John",
        Country = "USA",
        Orders = new List<Order>
        {
            new Order { Id = 4, Total = 300 }
        }
    }
};
            //assignment_1
            #region Q2


            //            var productNames = ProductList.Select(p => p.ProductName);

            //            foreach (var name in productNames)
            //            {
            //                Console.WriteLine(name);
            //            }
            #endregion
            #region Q3
            //var sortedProducts = ProductList
            //.OrderBy(p => p.UnitPrice);

            //foreach (var p in sortedProducts)
            //{
            //    Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");
            //}

            #endregion
            #region Q6
            //        var result = ProductList.Select(p => new
            //        {
            //            Name = p.ProductName,
            //            Price = p.UnitPrice,
            //            StockStatus = p.UnitsInStock > 0 ? "Available" : "Out of Stock"
            //        });

            //        foreach (var item in result)
            //        {
            //            Console.WriteLine($"{item.Name} | {item.Price} | {item.StockStatus}");
            //        }
            #endregion
            #region Q7

            //    var result = ProductList.Select((p, index) => new
            //    {
            //        Position = index + 1,   // 1-based
            //Name = p.ProductName });

            //    foreach (var item in result)
            //    {
            //        Console.WriteLine($"{item.Position}. {item.Name}");
            //    }

            #endregion
            #region Q8
            //var sortedProducts = ProductList
            //.OrderBy(p => p.Category)
            //.ThenByDescending(p => p.UnitPrice);

            //foreach (var p in sortedProducts)
            //{
            //    Console.WriteLine($"{p.Category} | {p.ProductName} | {p.UnitPrice}");
            //}
            #endregion
            #region Q11
            //var result = ProductList
            //.Select((product, index) => new
            //{
            //    Position = index + 1,
            //    product.ProductName
            //});

            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.Position}. {item.ProductName}");
            //}
            #endregion
            #region Q12
            String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            var sort = Arr.OrderBy(a => a.Length).ThenBy(word => word, StringComparer.OrdinalIgnoreCase);
            foreach (var word in sort)
            {
                Console.WriteLine(word);
            }
            #endregion
            //assignment_2
            #region Q1
            //var top3Expensive = ProductList
            //.OrderByDescending(p => p.UnitPrice)
            //.Take(3);

            //foreach (var product in top3Expensive)
            //{
            //    Console.WriteLine($"{product.ProductName} - {product.UnitPrice}");
            //}
            #endregion
            #region Q2
            //int pageSize = 5;
            //int pageNumber = 2;

            //var page2Products = ProductList
            //    .Skip((pageNumber - 1) * pageSize)
            //    .Take(pageSize);

            //foreach (var product in page2Products)
            //{
            //    Console.WriteLine($"{product.ProductName} - {product.UnitPrice}");
            //}
            #endregion
            #region q3
            //var result = ProductList
            //.OrderBy(p => p.UnitPrice)   // ensure it's ordered by price
            //.TakeWhile(p => p.UnitPrice < 25);

            //foreach (var product in result)
            //{
            //    Console.WriteLine($"{product.ProductName} - {product.UnitPrice}");
            //}
            #endregion
            #region q4
            //bool allInStock = ProductList
            //.Where(p => p.Category == "Seafood")
            //.All(p => p.UnitsInStock > 0);

            //Console.WriteLine(allInStock
            //    ? "All Seafood products are in stock"
            //    : "Some Seafood products are out of stock");
            #endregion
            #region q5
            //int[] ids = { 3, 9, 13, 18 };

            //bool exists = ids.Contains(9);

            //Console.WriteLine(exists? "9 exists in the list": "9 does not exist in the list");
            #endregion
            #region q6
            //var grouped = ProductList.GroupBy(p => p.Category);


            //foreach (var group in grouped)
            //{
            //    Console.WriteLine($"{group.Key} - {group.Count()} products");

            //    foreach (var product in group)
            //    {
            //        Console.WriteLine($"   {product.ProductName}");
            //    }
            //}
            #endregion
            #region q7
            //var result = ProductList.GroupBy(p => p.Category)
            //                        .Select(g => new

            //                        {
            //                            Category = g.Key,
            //                            ProductNames = g.Select(p => p.ProductName)
            //                        });

            //foreach (var group in result)
            //{
            //    Console.WriteLine(group.Category);

            //    foreach (var name in group.ProductNames)
            //    {
            //        Console.WriteLine($"   {name}");
            //    }
            //}
            #endregion
            #region q8
            //var result = ProductList.GroupBy(p => p.Category).Where(g => g.Count() > 3)
            //                           .Select(g => new
            //                            {
            //                                Category = g.Key,
            //                                ProductCount = g.Count()
            //                            });

            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.Category} - {item.ProductCount} products");
            //}
            #endregion
            #region q9
            //var result = from c in CustomerList
            //            group c by c.Country into g
            //            select new
            //            {
            //                Country = g.Key,
            //                Count = g.Count(),
            //                TotalOrderValue = g.Sum(c => c.Orders.Sum(o => o.Total))
            //            };

            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.Country} - {item.Count} customers - Total: {item.TotalOrderValue}");
            //}
            #endregion
            #region q10
            //var totalUnitsInStock = ProductList
            //.Sum(p => p.UnitsInStock);

            //Console.WriteLine($"Total units in stock: {totalUnitsInStock}");
            #endregion
            #region q11
            //var cheapestPrice = ProductList.Min(p => p.UnitPrice);
            //var mostExpensivePrice = ProductList.Max(p => p.UnitPrice);

            //Console.WriteLine($"Cheapest Price: {cheapestPrice}");
            //Console.WriteLine($"Most Expensive Price: {mostExpensivePrice}");
            #endregion
            #region q12
            //var categories = ProductList.Select(p => p.Category)
            //                            .Distinct();

            //foreach (var category in categories)
            //{
            //    Console.WriteLine(category);
            //}
            #endregion
            #region Q16
            //var product = ProductList.FirstOrDefault(p => p.UnitPrice > 50);

            //if (product != null)
            //{
            //    Console.WriteLine($"{product.ProductName} - {product.UnitPrice}");
            //}
            //else
            //{
            //    Console.WriteLine("No product found with price greater than $50");
            //}
            #endregion
            #region Q17
            //var product = ProductList.FirstOrDefault(p => p.UnitPrice > 500);

            //if (product != null)
            //{
            //    Console.WriteLine($"{product.ProductName} - {product.UnitPrice}");
            //}
            //else
            //{
            //    Console.WriteLine("No product found with price > $500");
            }
            #endregion

        }
    }
}
