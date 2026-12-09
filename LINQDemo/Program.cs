using System;
using System.Collections.Generic;
using System.Linq;
namespace LINQDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("Enter the number Size of an array:");
            //string  n=Console.ReadLine();

            //int[] marks = new int[int.Parse(n)];
            //Console.WriteLine("Enter the array Elements:");
            //for(int i=0;i<marks.Length;i++)
            //{
            //    marks[i]=int.Parse(Console.ReadLine());
            //}

            //var result = (from mark in marks
            //              where mark > 50
            //              select mark);
            //Console.WriteLine("Elements greater than 50:");
            //foreach(var m in result)
            //    Console.WriteLine(m
            //Product p1=new Product();

            List<Product> p = new List<Product>()
{
    new Product
    {
        ProductId = 101,
        ProductName = "Samsung Galaxy S24",
        ProductPrice = 75000,
        ProductQuantity = 10,
        ProductCategoryId = 1,
        ProductBrandName = "Samsung"
    },

    new Product
    {
        ProductId = 102,
        ProductName = "OnePlus 12",
        ProductPrice = 65000,
        ProductQuantity = 15,
        ProductCategoryId = 1,
        ProductBrandName = "OnePlus"
    },

    new Product
    {
        ProductId = 103,
        ProductName = "iPhone 16",
        ProductPrice = 80000,
        ProductQuantity = 8,
        ProductCategoryId = 1,
        ProductBrandName = "Apple"
    },

    new Product
    {
        ProductId = 104,
        ProductName = "HP Pavilion Laptop",
        ProductPrice = 60000,
        ProductQuantity = 5,
        ProductCategoryId = 2,
        ProductBrandName = "HP"
    },

    new Product
    {
        ProductId = 105,
        ProductName = "Dell Wireless Mouse",
        ProductPrice = 1200,
        ProductQuantity = 25,
        ProductCategoryId = 3,
        ProductBrandName = "Dell"
    }
};
            foreach (Product product in p)
            {
                Console.WriteLine($"ID: {product.ProductId}");
                Console.WriteLine($"Name: {product.ProductName}");
                Console.WriteLine($"Price: {product.ProductPrice}");
                Console.WriteLine($"Quantity: {product.ProductQuantity}");
                Console.WriteLine($"Category ID: {product.ProductCategoryId}");
                Console.WriteLine($"Brand: {product.ProductBrandName}");
                Console.WriteLine("-----------------------");
            }
            Console.WriteLine("..............................................");
            Console.WriteLine("After performing the query:");
            
            var result= from product in p
                        where product.ProductPrice > 50000
                        select product;

            foreach (Product product in result)
            {
                Console.WriteLine($"ID: {product.ProductId}");
                Console.WriteLine($"Name: {product.ProductName}");
                Console.WriteLine($"Price: {product.ProductPrice}");
                Console.WriteLine($"Quantity: {product.ProductQuantity}");
                Console.WriteLine($"Category ID: {product.ProductCategoryId}");
                Console.WriteLine($"Brand: {product.ProductBrandName}");
                Console.WriteLine("-----------------------");
            }
            var result1= from product in p
                         group product by product.ProductCategoryId into g
                         select new
                         {
                             CategoryId = g.Key,
                             Products = g.ToList()
                         };
            foreach(var res in result1)
                Console.WriteLine();







        }
    }
}
