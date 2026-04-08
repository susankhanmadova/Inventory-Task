using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp11
{

    public class Program
    {
        static void Main(string[] args)
        {
            Inventory<Product> inventory = new Inventory<Product>();
            List<Product> products = new List<Product>();
            Product product_1 = new Product("masin", 100);
            Product product_2 = new Product("oyuncaq", 10);
            Product product_3 = new Product("kitab", 5);
            inventory.Add(product_1);
            inventory.Add(product_2);
            inventory.Add(product_3);
            Console.WriteLine("Mehsullar");
            inventory.GetAll();
            Console.WriteLine("-----------------------");
            Console.WriteLine("2. mehsul silindi");
            inventory.Remove(product_2);
            inventory.GetAll();
            inventory.Remove(product_2);
            Console.WriteLine("-----------------------");
            Console.WriteLine("1. index");

            try
            {
                inventory.FindByIndex(1);
            }
            catch (Exception ex)
            { Console.WriteLine(ex.Message); }

            Inventory<User> ınventory = new Inventory<User>();
            List<User> users = new List<User>();
            User user_1 = new User("Leyla",15);
            User user_2 = new User("Susan", 21);
            User user_3 = new User("Aydan", 20);
            ınventory.Add(user_1);
            ınventory.Add(user_2);
            ınventory.Add(user_3);
            Console.WriteLine("                  ");
            Console.WriteLine("Users:");
            ınventory.GetAll();
            Console.WriteLine("1. index");
            try
            {
                ınventory.FindByIndex(1);
            }
            catch (Exception ex)
            { Console.WriteLine(ex.Message); }
           


        }
    }
}
