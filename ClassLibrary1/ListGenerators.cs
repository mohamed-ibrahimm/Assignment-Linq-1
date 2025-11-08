using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    public static class ListGenerators
    {
        public class Product
        {
            public string Name { get; set; }      
            public string Category { get; set; } 
            public double UnitPrice { get; set; } 
            public int UnitsInStock { get; set; }  
        }
        public class Order
        {
            public int OrderID { get; set; }
            public double Total { get; set; }
            public DateTime OrderDate { get; set; }
        }

        public static List<Product> GetProducts() => new List<Product>
        {
            new Product { Name="Apple",    UnitPrice=1.5, UnitsInStock=0 },
            new Product { Name="Banana",   UnitPrice=2.0, UnitsInStock=10 },
            new Product { Name="Cherry",   UnitPrice=4.0, UnitsInStock=3 },
            new Product { Name="Dates",    UnitPrice=5.5, UnitsInStock=0 },
            new Product { Name="Eggplant", UnitPrice=3.2, UnitsInStock=5 },
            new Product { Name="Fig",      UnitPrice=6.0, UnitsInStock=2 },
        };
        public static List<Order> GetOrders() => new List<Order>
        {
            new Order { OrderID=1, Total=150.0, OrderDate=new DateTime(1997,5,1) },
            new Order { OrderID=2, Total=450.0, OrderDate=new DateTime(1998,3,12) },
            new Order { OrderID=3, Total=750.0, OrderDate=new DateTime(1999,7,21) },
            new Order { OrderID=4, Total=49.99, OrderDate=new DateTime(2001,1,5) },
            new Order { OrderID=5, Total=499.99, OrderDate=new DateTime(1998,11,30) },
        };
        public static string[] Words => new[] { "aPPLE", "BlUeBeRrY", "cHeRry" };
        public static int[] IntArr => new[] { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
        public static int[] NumbersA => new[] { 0, 2, 4, 5, 6, 8, 9 };
        public static int[] NumbersB => new[] { 1, 3, 5, 7, 8 };
        public static string[] MixedWords => new[] { "APPLE", "AbAcUs", "bRaNcH", "BlUeBeRy", "ClOvEr", "cHeRry" };
        public static string[] Digits => new[] { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
    }
}

