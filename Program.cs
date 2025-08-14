namespace C44_G00_Linq02
{
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Threading;
    using static C44_G00_Linq02.ListGenerator;
    using static System.Runtime.InteropServices.JavaScript.JSType;

    internal class Program
    {
        static void Main(string[] args)
        {
            #region LINQ - Element Operators
            #region 1. Get first Product out of Stock 


            //var Result = ProductsList.Where(p=>p.UnitsInStock==0).First();
            //Console.WriteLine(Result);
            #endregion

            #region 2. Return the first product whose Price > 1000, unless there is no match, in which case null is returned.

            //var Result = ProductsList.FirstOrDefault(p => p.UnitPrice > 1000);
            //Console.WriteLine(Result);
            #endregion

            #region 3. Retrieve the second number greater than 5   Int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };



            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var res=Arr.Where(a=>a>5).ElementAt(1);
            //Console.WriteLine(res);
            #endregion

            #endregion

            #region LINQ - Aggregate Operators
            #region 1:Uses Count to get the number of odd numbers in the array
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var res = Arr.Count(x => x % 2 != 0);
            //Console.WriteLine(res); 

            #endregion

            #region 2:Return a list of customers and how many orders each has.


            //var res = CustomersList.Select(x => new
            //{
            //    customer_name = x.CustomerName,

            //    Order = x.Orders.Count(),


            //});
            //foreach (var item in res)
            //{
            //Console.WriteLine(item);


            #endregion

            #region 3:Return a list of categories and how many products each has
            //var res = ProductsList.Select(x => new
            //{
            //    CategoryName = x.Category,

            //    ProductCount = x.UnitsInStock.ToString().Count(),


            //});
            //foreach (var item in res)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region 4:Get the total of the numbers in an array.
            //    int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var res = Arr.Sum();
            //Console.WriteLine(res);
            #endregion

            #region 5.Get the total number of characters of all words in dictionary_english.txt(Read dictionary_english.txt into Array of String First).
            //string[] words = File.ReadAllLines("dictionary_english.txt");

            //var res = words.Sum(x => x.Length);
            //Console.WriteLine(res);

            #endregion

            #region 6. Get the length of the shortest word in dictionary_english.txt (Read dictionary_english.txt into Array of String First).
            //var Result = words.Min(word => word.Length);
            //Console.WriteLine(Result);


            #endregion

            #region 7.Get the length of the longest word in dictionary_english.txt (Read dictionary_english.txt into Array of String First).
            //var Result = words.Max(word => word.Length);
            //Console.WriteLine(Result);



            #endregion

            #region 8. Get the average length of the words in dictionary_english.txt (Read dictionary_english.txt into Array of String First).
            //var Result = words.Average(word => word.Length);
            //Console.WriteLine(Result);

            #endregion

            #endregion

            #region LINQ - Ordering Operators
            #region 1: Sort a list of products by name
            //var res = ProductsList.OrderBy(x => x.ProductName);
            //foreach ( var item in res )
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region 2:Uses a custom comparer to do a case-insensitive sort of the words in an array.
            //string[] Arr = {"aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry"};
            //var Result = Arr.OrderBy(x =>x,StringComparer.OrdinalIgnoreCase);
            //foreach (var x in Result)
            //{
            //    Console.WriteLine(x);
            //}
            #endregion

            #region 3:Sort a list of products by units in stock from highest to lowest.
            //var res = ProductsList.OrderByDescending(x => x.UnitsInStock);
            //foreach ( var x in res )
            //{
            //    Console.WriteLine(x);
            //}
            #endregion

            #region 4:Sort a list of digits, first by length of their name, and then alphabetically by the name itself.
            //string[] Arr = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};
            //var res = Arr.OrderBy(x => x.Length).ThenBy(x => x);
            //foreach (var x in res)
            //{
            //    Console.WriteLine(x);
            //}
            #endregion

            #region 5:Sort first by-word length and then by a case-insensitive sort of the words in an array.
            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var res=Arr.OrderBy(x=>x.Length).ThenBy(x=>x,StringComparer.OrdinalIgnoreCase);
            //foreach(var x in res)
            //{
            //    Console.WriteLine(x);
            //}

            #endregion

            #region 6:Sort a list of products, first by category, and then by unit price, from highest to lowest.
            //var res=ProductsList.OrderBy(x=>x.Category).ThenByDescending(x=>x.UnitPrice);
            //foreach(var item in res)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region 7:Sort first by-word length and then by a case-insensitive descending sort of the words in an array.
            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var res=Arr.OrderBy(x => x.Length).ThenByDescending(x=>x,StringComparer.OrdinalIgnoreCase);
            //foreach(var x in res) 
            //{
            //    Console.WriteLine(x);
            //}
            #endregion

            #region 8:Create a list of all digits in the array whose second letter is 'i' that is reversed from the order in the original array
            //string[] Arr = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};
            //var res = Arr.Where(x => x[1].Equals('i')).Reverse().ToList();
            //foreach (var x in res)
            //{
            //    Console.WriteLine(x);
            //}

            #endregion

            #region
            #endregion
            #endregion

            #region LINQ – Transformation Operators
            #region  Return a sequence of just the names of a list of products
            //var res = ProductsList.Select(x => x.ProductName);
            //foreach(var item in res)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region 2. Produce a sequence of the uppercase and lowercase versions of each word in the original array (Anonymous Types).

            //String[] word = { "aPPLE", "BlUeBeRrY", "cHeRry" };
            //var Result = word.Select(x => new { UpperCase = x.ToUpper(), LowerCase = x.ToLower() });
            //foreach (var x in Result)
            //{
            //    Console.WriteLine(x);
            //}

            #endregion

            #region 3: Produce a sequence containing some properties of Products, including UnitPrice which is renamed to Price in the resulting type.
            //var res = ProductsList.Select(x => new
            //{
            //    x.ProductID,
            //    x.ProductName,
            //    Price=x.UnitPrice,

            //});
            //foreach (var item in res)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region 4:dDetermine if the value of int in an array matches their position in the array.
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = Arr.Select((value, index) => new
            //{
            //    Value = value,
            //    IsMatch = value == index
            //});
            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.Value} => {item.IsMatch}");
            //}




            #endregion
            #endregion


                


        }

    }
}
