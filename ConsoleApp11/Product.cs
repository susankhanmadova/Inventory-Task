using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp11
{
    public class Product
    {
        public string Name { get; set; }
        public int Price { get; set; }
        public Product(string name, int price)
        {
            this.Name = name;
            this.Price = price;
        }
        public override string ToString()
        {
           return $"Name: {Name}    Price: {Price}";
        }
    }
}
