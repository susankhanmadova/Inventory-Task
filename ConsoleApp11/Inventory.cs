using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp11
{
    public class Inventory<T>:Exception
    {
        private List<T> items;
        public Inventory()
        {
            items = new List<T>();
        }
        public void Add(T item)
        {
            items.Add(item);
        }
        public void Remove(T item)
        {
            if (items.Contains(item))
            {
                items.Remove(item);
            }
            else
            {
                Console.WriteLine("Item tapilmadi");
            }
        }
        public void GetAll()
        {
            foreach (var item in items)
            {
                Console.WriteLine(item);
            }
        }
        public void FindByIndex(int index)
        {
            if (index < 0 || index >= items.Count)
            {
               
                Console.WriteLine(default(T));
            }
            else
            { Console.WriteLine(items[index]); }
        }
    }
}
