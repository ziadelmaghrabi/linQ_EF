using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.WebSockets;
namespace linq2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //// 1. Find all products that are out of stock
            //var outOfStock = ListGenerators.ProductList
            //    .Where(p => p.UnitsInStock == 0);

            //Console.WriteLine("Products out of stock:");
            //foreach (var p in outOfStock)
            //{
            //    Console.WriteLine(p.ProductName);
            //}
            //Console.WriteLine("\n-----------------------------\n");

            //// 2. Find all products that are in stock and cost more than 3.00 per unit
            //var expensiveInStock = ListGenerators.ProductList
            //                         .Where(p => p.UnitsInStock > 0 && p.UnitPrice > 3.00M);

            //Console.WriteLine("Products in stock and cost more than 3.00:");
            //foreach (var p in expensiveInStock)
            //    Console.WriteLine($"{p.ProductName} - ${p.UnitPrice}");

            //Console.WriteLine("\n-----------------------------\n");
            //// 3. Returns digits whose name is shorter than their value
            //string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            //var shortNameDigits = Arr
            //                      .Where((name, index) => name.Length < index);

            //Console.WriteLine("Digits whose name is shorter than their value:");
            //foreach (var digit in shortNameDigits)
            //    Console.WriteLine($"{digit}");

            //Console.WriteLine("\n-----------------------------\n");

            // 1. Get first Product out of Stock
            //var firstOutOfStock = ListGenerators.ProductList
            //                        .First(p => p.UnitsInStock == 0);

            //Console.WriteLine("First product out of stock:");
            //Console.WriteLine(firstOutOfStock.ProductName);

            //Console.WriteLine("\n---------------------------\n");
            //// 2. Return the first product whose Price > 1000, or null if none
            //var expensiveProduct = ListGenerators.ProductList
            //                        .FirstOrDefault(p => p.UnitPrice > 1000);

            //Console.WriteLine("First product with price > 1000:");
            //if (expensiveProduct != null)
            //    Console.WriteLine(expensiveProduct.ProductName);
            //else
            //    Console.WriteLine("No product found with price > 1000");

            //Console.WriteLine("\n---------------------------\n");


            //// 3. Retrieve the second number greater than 5
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var secondGreaterThanFive = Arr
            //                            .Where(n => n > 5)
            //                            .Skip(1)
            //                            .FirstOrDefault();

            //Console.WriteLine("Second number greater than 5:");
            //Console.WriteLine(secondGreaterThanFive);
            //Console.WriteLine("\n---------------------------\n");

            //// 1. Uses Count to get the number of odd numbers in the array
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var oddCount = Arr.Count(n => n % 2 != 0);
            //Console.WriteLine("Number of odd numbers: " + oddCount);

            //Console.WriteLine("\n---------------------------\n");

            //// 2. Return a list of customers and how many orders each has
            //var customerOrders = ListGenerators.CustomerList
            //                    .Select(c => new { CustomerName = c.Name, OrdersCount = c.Orders.Count(o => o != null) });

            //Console.WriteLine("Customers and their number of orders:");
            //foreach (var c in customerOrders)
            //{
            //    Console.WriteLine($"{c.CustomerName}: {c.OrdersCount} orders");
            //}

            //Console.WriteLine("\n---------------------------\n");

            //// 3. Return a list of categories and how many products each has
            //var categoryCounts = ListGenerators.ProductList
            //                    .GroupBy(p => p.Category)
            //                    .Select(g => new { Category = g.Key, ProductCount = g.Count() });

            //Console.WriteLine("Categories and their product counts:");
            //foreach (var c in categoryCounts)
            //{
            //    Console.WriteLine($"{c.Category}: {c.ProductCount} products");
            //}

            //Console.WriteLine("\n---------------------------\n");

            //// 4. Get the total of the numbers in an array
            //var total = Arr.Sum();
            //Console.WriteLine("Total of numbers in array: " + total);

            //Console.WriteLine("\n---------------------------\n");

            //            // 1. Sort a list of products by name
            //var productsByName = ListGenerators.ProductList
            //                     .OrderBy(p => p.ProductName);
            //Console.WriteLine("Products sorted by name:");
            //foreach (var p in productsByName)
            //    Console.WriteLine(p.ProductName);

            //Console.WriteLine("\n---------------------------\n");

            //// 2. Case-insensitive sort of the words in an array
            //string[] Arr1 = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var sortedWordsCI = Arr1.OrderBy(w => w, StringComparer.OrdinalIgnoreCase);
            //Console.WriteLine("Case-insensitive sorted words:");
            //foreach (var w in sortedWordsCI)
            //    Console.WriteLine(w);

            //Console.WriteLine("\n---------------------------\n");

            //// 3. Sort a list of products by units in stock from highest to lowest
            //var productsByStockDesc = ListGenerators.ProductList
            //                           .OrderByDescending(p => p.UnitsInStock);
            //Console.WriteLine("Products sorted by units in stock (desc):");
            //foreach (var p in productsByStockDesc)
            //    Console.WriteLine($"{p.ProductName}: {p.UnitsInStock}");

            //Console.WriteLine("\n---------------------------\n");

            //// 4. Sort digits first by length, then alphabetically
            //string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            //var sortedDigits = digits.OrderBy(d => d.Length).ThenBy(d => d);
            //Console.WriteLine("Digits sorted by length then alphabetically:");
            //foreach (var d in sortedDigits)
            //    Console.WriteLine(d);

            //Console.WriteLine("\n---------------------------\n");

            //// 5. Sort first by word length, then case-insensitive sort
            //string[] words = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var sortedWordsByLengthCI = words.OrderBy(w => w.Length)
            //                                 .ThenBy(w => w, StringComparer.OrdinalIgnoreCase);
            //Console.WriteLine("Words sorted by length then case-insensitive:");
            //foreach (var w in sortedWordsByLengthCI)
            //    Console.WriteLine(w);

            //Console.WriteLine("\n---------------------------\n");

            //// 6. Sort products first by category, then by unit price descending
            //var productsByCategoryAndPrice = ListGenerators.ProductList
            //                               .OrderBy(p => p.Category)
            //                               .ThenByDescending(p => p.UnitPrice);
            //Console.WriteLine("Products sorted by category then unit price (desc):");
            //foreach (var p in productsByCategoryAndPrice)
            //    Console.WriteLine($"{p.Category}: {p.ProductName} - {p.UnitPrice}");

            //Console.WriteLine("\n---------------------------\n");

            //// 7. Sort by word length then case-insensitive descending sort
            //var sortedWordsByLengthCIDesc = words.OrderBy(w => w.Length)
            //                                     .ThenByDescending(w => w, StringComparer.OrdinalIgnoreCase);
            //Console.WriteLine("Words sorted by length then case-insensitive descending:");
            //foreach (var w in sortedWordsByLengthCIDesc)
            //    Console.WriteLine(w);

            //Console.WriteLine("\n---------------------------\n");

            //// 8. Digits whose second letter is 'i' in reversed original order
            //var digitsSecondLetterIReversed = digits
            //                                  .Where(d => d.Length > 1 && d[1] == 'i')
            //                                  .Reverse();
            //Console.WriteLine("Digits with second letter 'i' reversed:");
            //foreach (var d in digitsSecondLetterIReversed)
            //    Console.WriteLine(d);

            //Console.WriteLine("\n---------------------------\n");

            //// 1. Return a sequence of just the names of a list of products
            //var productNames = ListGenerators.ProductList
            //                    .Select(p => p.ProductName);
            //Console.WriteLine("Product Names:");
            //foreach (var name in productNames)
            //    Console.WriteLine(name);

            //Console.WriteLine("\n---------------------------\n");

            //// 2. Produce a sequence of uppercase and lowercase versions of each word (Anonymous Types)
            //string[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };
            //var upperLowerWords = words.Select(w => new { Upper = w.ToUpper(), Lower = w.ToLower() });
            //Console.WriteLine("Uppercase and Lowercase:");
            //foreach (var w in upperLowerWords)
            //    Console.WriteLine($"Upper: {w.Upper}, Lower: {w.Lower}");

            //Console.WriteLine("\n---------------------------\n");

            //// 3. Produce a sequence containing some properties of Products, UnitPrice renamed to Price
            //var productInfo = ListGenerators.ProductList
            //                  .Select(p => new { p.ProductName, p.Category, Price = p.UnitPrice });
            //Console.WriteLine("Product info with Price renamed:");
            //foreach (var p in productInfo)
            //    Console.WriteLine($"Name: {p.ProductName}, Category: {p.Category}, Price: {p.Price}");

            //Console.WriteLine("\n---------------------------\n");

            //// 4. Determine if the value of ints in an array match their position
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var inPlace = Arr.Select((num, idx) => new { Number = num, InPlace = num == idx });
            //Console.WriteLine("Number: In-place?");
            //foreach (var item in inPlace)
            //    Console.WriteLine($"{item.Number}: {item.InPlace}");

            //Console.WriteLine("\n---------------------------\n");

            //// 5. Returns all pairs of numbers from both arrays such that numbersA < numbersB
            //int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            //int[] numbersB = { 1, 3, 5, 7, 8 };
            //var pairs = from a in numbersA
            //            from b in numbersB
            //            where a < b
            //            select new { A = a, B = b };
            //Console.WriteLine("Pairs where a < b:");
            //foreach (var p in pairs)
            //    Console.WriteLine($"{p.A} is less than {p.B}");

            //Console.WriteLine("\n---------------------------\n");

            //// 6. Select all orders where the order total is less than 500.00
            //var smallOrders = ListGenerators.CustomerList
            //                  .SelectMany(c => c.Orders)
            //                  .Where(o => o.Total < 500.0);
            //Console.WriteLine("Orders with total < 500:");
            //foreach (var o in smallOrders)
            //    Console.WriteLine(o);

            //Console.WriteLine("\n---------------------------\n");

            //// 7. Select all orders where the order was made in 1998 or later
            //var recentOrders = ListGenerators.CustomerList
            //                   .SelectMany(c => c.Orders)
            //                   .Where(o => o.OrderDate.Year >= 1998);
            //Console.WriteLine("Orders from 1998 or later:");
            //foreach (var o in recentOrders)
            //    Console.WriteLine(o);
            //Console.WriteLine("\n---------------------------\n");

            //// 1. Count odd numbers in the array
            //int[] Arr1 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //int oddCount = Arr1.Count(n => n % 2 != 0);
            //Console.WriteLine($"Number of odd numbers: {oddCount}");

            //Console.WriteLine("\n---------------------------\n");

            //// 2. List of customers and how many orders each has
            //var customerOrders = ListGenerators.CustomerList
            //                      .Select(c => new { c.Name, OrderCount = c.Orders.Length });
            //Console.WriteLine("Customer Orders:");
            //foreach (var c in customerOrders)
            //    Console.WriteLine($"{c.Name} has {c.OrderCount} orders");

            //Console.WriteLine("\n---------------------------\n");

            //// 3. List of categories and how many products each has
            //var categoryCount = ListGenerators.ProductList
            //                   .GroupBy(p => p.Category)
            //                   .Select(g => new { Category = g.Key, Count = g.Count() });
            //Console.WriteLine("Products per category:");
            //foreach (var cat in categoryCount)
            //    Console.WriteLine($"{cat.Category}: {cat.Count}");

            //Console.WriteLine("\n---------------------------\n");

            //// 4. Total of numbers in array
            //int total = Arr1.Sum();
            //Console.WriteLine($"Total of numbers: {total}");





            //Console.WriteLine("\n---------------------------\n");

            //// 6. Total units in stock for each product category
            //var stockByCategory = ListGenerators.ProductList
            //                      .GroupBy(p => p.Category)
            //                      .Select(g => new { Category = g.Key, TotalStock = g.Sum(p => p.UnitsInStock) });
            //Console.WriteLine("Total units in stock per category:");
            //foreach (var item in stockByCategory)
            //    Console.WriteLine($"{item.Category}: {item.TotalStock}");

            //Console.WriteLine("\n---------------------------\n");



            //// 8. Cheapest price among each category's products
            //var cheapestPricePerCategory = ListGenerators.ProductList
            //                           .GroupBy(p => p.Category)
            //                           .Select(g => new { Category = g.Key, CheapestPrice = g.Min(p => p.UnitPrice) });
            //Console.WriteLine("Cheapest price per category:");
            //foreach (var item in cheapestPricePerCategory)
            //    Console.WriteLine($"{item.Category}: {item.CheapestPrice}");

            //Console.WriteLine("\n---------------------------\n");

            //// 9. Products with the cheapest price in each category (using Let)
            //var cheapestProducts = ListGenerators.ProductList
            //                        .GroupBy(p => p.Category)
            //                        .Select(g => {
            //                            var minPrice = g.Min(p => p.UnitPrice);
            //                            return new { Category = g.Key, Products = g.Where(p => p.UnitPrice == minPrice) };
            //                        });
            //Console.WriteLine("Products with cheapest price per category:");
            //foreach (var g in cheapestProducts)
            //{
            //    Console.WriteLine($"Category: {g.Category}");
            //    foreach (var p in g.Products)
            //        Console.WriteLine($"  {p.ProductName} - {p.UnitPrice}");
            //}




            //Console.WriteLine("\n---------------------------\n");

            //// 11. Most expensive price among each category's products
            //var mostExpensivePricePerCategory = ListGenerators.ProductList
            //                               .GroupBy(p => p.Category)
            //                               .Select(g => new { Category = g.Key, MostExpensive = g.Max(p => p.UnitPrice) });
            //Console.WriteLine("Most expensive price per category:");
            //foreach (var item in mostExpensivePricePerCategory)
            //    Console.WriteLine($"{item.Category}: {item.MostExpensive}");

            //Console.WriteLine("\n---------------------------\n");

            //// 12. Products with most expensive price in each category
            //var expensiveProducts = ListGenerators.ProductList
            //                         .GroupBy(p => p.Category)
            //                         .Select(g => {
            //                             var maxPrice = g.Max(p => p.UnitPrice);
            //                             return new { Category = g.Key, Products = g.Where(p => p.UnitPrice == maxPrice) };
            //                         });
            //Console.WriteLine("Products with most expensive price per category:");
            //foreach (var g in expensiveProducts)
            //{
            //    Console.WriteLine($"Category: {g.Category}");
            //    foreach (var p in g.Products)
            //        Console.WriteLine($"  {p.ProductName} - {p.UnitPrice}");
            //}





            //Console.WriteLine("\n---------------------------\n");

            //// 14. Average price of each category's products
            //var avgPricePerCategory = ListGenerators.ProductList
            //                        .GroupBy(p => p.Category)
            //                        .Select(g => new { Category = g.Key, AvgPrice = g.Average(p => p.UnitPrice) });
            //Console.WriteLine("Average price per category:");
            //foreach (var item in avgPricePerCategory)
            //    Console.WriteLine($"{item.Category}: {item.AvgPrice}");
            //Console.WriteLine("\n---------------------------\n");

    //        var sortedByName = ListGenerators.ProductList
    //                 .OrderBy(p => p.ProductName);

    //        foreach (var p in sortedByName)
    //            Console.WriteLine(p.ProductName);
    //        Console.WriteLine("\n---------------------------\n");

    //        string[] words = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

    //        var sortedCaseInsensitive = words
    //            .OrderBy(w => w, StringComparer.OrdinalIgnoreCase);

    //        foreach (var w in sortedCaseInsensitive)
    //            Console.WriteLine(w);
             
    //        Console.WriteLine("\n---------------------------\n");
    //        var sortedByStock = ListGenerators.ProductList
    //                 .OrderByDescending(p => p.UnitsInStock);

    //        foreach (var p in sortedByStock)
    //            Console.WriteLine($"{p.ProductName} - {p.UnitsInStock}");

    //        Console.WriteLine("\n---------------------------\n");


    //        string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

    //        var sortedDigits = digits
    //            .OrderBy(d => d.Length)
    //            .ThenBy(d => d);

    //        foreach (var d in sortedDigits)
    //            Console.WriteLine(d);
             

    //        Console.WriteLine("\n---------------------------\n");
 

    //        var sortedWordsLengthCI = words
    //.OrderBy(w => w.Length)
    //.ThenBy(w => w, StringComparer.OrdinalIgnoreCase);

    //        foreach (var w in sortedWordsLengthCI)
    //            Console.WriteLine(w);

    //        Console.WriteLine("\n---------------------------\n");
    //        var sortedByCategoryPrice = ListGenerators.ProductList
    //.OrderBy(p => p.Category)
    //.ThenByDescending(p => p.UnitPrice);

    //        foreach (var p in sortedByCategoryPrice)
    //            Console.WriteLine($"{p.Category} - {p.ProductName} - {p.UnitPrice}");


    //        Console.WriteLine("\n---------------------------\n");

    //        var sortedWordsLengthCIDesc = words
    //.OrderBy(w => w.Length)
    //.ThenByDescending(w => w, StringComparer.OrdinalIgnoreCase);

    //        foreach (var w in sortedWordsLengthCIDesc)
    //            Console.WriteLine(w);

            Console.WriteLine("\n---------------------------\n");
            // 1. Sort a list of products by name
            var SortedByName = ListGenerators.ProductList
                                 .OrderBy(p => p.ProductName);

            Console.WriteLine("1. Products sorted by name:");
            foreach (var p in SortedByName)
                Console.WriteLine(p.ProductName);

            Console.WriteLine("\n----------------------\n");

            // 2. Case-insensitive sort of words in an array
            string[] words = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            var SortedCaseInsensitive = words
                .OrderBy(w => w, StringComparer.OrdinalIgnoreCase);

            Console.WriteLine("2. Words sorted case-insensitive:");
            foreach (var w in SortedCaseInsensitive)
                Console.WriteLine(w);

            Console.WriteLine("\n----------------------\n");

            // 3. Sort products by units in stock descending
            var SortedByStock = ListGenerators.ProductList
                                 .OrderByDescending(p => p.UnitsInStock);

            Console.WriteLine("3. Products sorted by units in stock descending:");
            foreach (var p in SortedByStock)
                Console.WriteLine($"{p.ProductName} - {p.UnitsInStock}");

            Console.WriteLine("\n----------------------\n");

            //4.Sort digits by length of name, then alphabetically
            string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            var sortedDigits = digits
                .OrderBy(d => d.Length)
                .ThenBy(d => d);

            Console.WriteLine("4. Digits sorted by length then alphabetically:");
            foreach (var d in sortedDigits)
                Console.WriteLine(d);

            Console.WriteLine("\n----------------------\n");

            // 5. Sort words by length, then case-insensitive alphabetical
            var SortedWordsLengthCI = words
                .OrderBy(w => w.Length)
                .ThenBy(w => w, StringComparer.OrdinalIgnoreCase);

            Console.WriteLine("5. Words sorted by length then case-insensitive:");
            foreach (var w in SortedWordsLengthCI)
                Console.WriteLine(w);

            Console.WriteLine("\n----------------------\n");

            // 6. Sort products by category, then by unit price descending
            var SortedByCategoryPrice = ListGenerators.ProductList
                .OrderBy(p => p.Category)
                .ThenByDescending(p => p.UnitPrice);

            Console.WriteLine("6. Products sorted by category then unit price descending:");
            foreach (var p in SortedByCategoryPrice)
                Console.WriteLine($"{p.Category} - {p.ProductName} - {p.UnitPrice}");

            Console.WriteLine("\n----------------------\n");

            // 7. Sort words by length, then case-insensitive descending
            var sortedWordsLengthCIDesc = words
                .OrderBy(w => w.Length)
                .ThenByDescending(w => w, StringComparer.OrdinalIgnoreCase);

            Console.WriteLine("7. Words sorted by length then case-insensitive descending:");
            foreach (var w in sortedWordsLengthCIDesc)
                Console.WriteLine(w);
 

        }
    }
}