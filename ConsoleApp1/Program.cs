using System;
using ClassLibrary1;
using System.Collections.Generic;
using System.Linq;

namespace ConsoleApp1
{
    public class Program
    {
        static void RunAssignment1()
        {
            var products = ListGenerators.GetProducts();

            var outOfStock = from p in products
                             where p.UnitsInStock == 0 
                             select p;

            Console.WriteLine("1️⃣ Out of stock products:");
            foreach (var p in outOfStock)
                Console.WriteLine($"- {p.Name}");

            var inStockAndExpensive = from p in products
                                      where p.UnitsInStock > 0 && p.UnitPrice > 3
                                      select p;

            Console.WriteLine("\n2️⃣ In stock and cost > 3:");
            foreach (var p in inStockAndExpensive)
                Console.WriteLine($"- {p.Name} (${p.UnitPrice})");

            string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };


            var shortNames = from n in Arr.Select((val, index) => new { val, index }) 
                             where n.val.Length < n.index 
                             select n.val;

            Console.WriteLine("\n3️⃣ Digits with shorter names than their value:");
            foreach (var n in shortNames)
                Console.WriteLine($"- {n}");
        }

        public class IgnoreCase : IComparer<string>
        {
            public int Compare(string x, string y) => string.Compare(x, y, true);
        }

        static void RunAssignment2()
        {
            var products = ListGenerators.GetProducts();   
            var mix = ListGenerators.MixedWords;          
            var digits = ListGenerators.Digits;          

            Console.WriteLine("1) By Name:");
            products.OrderBy(p => p.Name).ToList().ForEach(p => Console.WriteLine(p.Name));

            Console.WriteLine("\n2) Case-insensitive sort:");
            mix.OrderBy(x => x, new IgnoreCase()).ToList().ForEach(Console.WriteLine);


            Console.WriteLine("\n3) Stock Desc:");
            products.OrderByDescending(p => p.UnitsInStock)
                    .ToList().ForEach(p => Console.WriteLine($"{p.Name}:{p.UnitsInStock}"));

            Console.WriteLine("\n4) Digits by length then alpha:");
            digits.OrderBy(x => x.Length).ThenBy(x => x).ToList().ForEach(Console.WriteLine);

        }
        static void RunAssignment3()
        {
            var products = ListGenerators.GetProducts();    
            var orders = ListGenerators.GetOrders();        
            var words = ListGenerators.Words;              
            var ints = ListGenerators.IntArr;              
            var a = ListGenerators.NumbersA;                
            var b = ListGenerators.NumbersB;

            Console.WriteLine("1) Product names:");
            var names = products.Select(p => p.Name);       
            foreach (var n in names) Console.WriteLine($"- {n}");

   
            Console.WriteLine("\n2) Upper + Lower (anonymous types):");
            var upsDowns = words.Select(w => new { Upper = w.ToUpper(), Lower = w.ToLower() }); 
            foreach (var x in upsDowns) Console.WriteLine($"- {x.Upper} | {x.Lower}");

            Console.WriteLine("\n3) Project Product props (Name + Price):");
            var proj = products.Select(p => new { p.Name, Price = p.UnitPrice }); 
            foreach (var p in proj) Console.WriteLine($"- {p.Name} : {p.Price}");

            Console.WriteLine("\n4) Number - In-place check (value == index):");
            var inPlace = ints.Select((val, idx) => new { Number = val, InPlace = (val == idx) }); 
            foreach (var it in inPlace) Console.WriteLine($"- {it.Number} : {it.InPlace}");

            Console.WriteLine("\n5) Pairs where a < b:");
            var pairs = from x in a
                        from y in b
                        where x < y
                        select new { A = x, B = y };            
            foreach (var p in pairs) Console.WriteLine($"- {p.A} is less than {p.B}");

            Console.WriteLine("\n6) Orders with total < 500:");
            var smallOrders = orders.Where(o => o.Total < 500.0); 
            foreach (var o in smallOrders) Console.WriteLine($"- ID:{o.OrderID} Total:{o.Total} Date:{o.OrderDate:yyyy-MM-dd}");

            Console.WriteLine("\n7) Orders from 1998 or later:");
            var recent = orders.Where(o => o.OrderDate.Year >= 1998); 
            foreach (var o in recent) Console.WriteLine($"- ID:{o.OrderID} Date:{o.OrderDate:yyyy-MM-dd} Total:{o.Total}");

        }
        static void Main(string[] args)
        {

            //RunAssignment1();
            //RunAssignment2();
            RunAssignment3();
        }
    }
}
