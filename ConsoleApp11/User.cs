using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp11
{
    public class User
    {
        public string UserName { get; set; }
        public int Age { get; set; }
        public User(string userName, int age)
        {
            this.UserName = userName;
            this.Age = age;
        }
        public override string ToString()
        {
          //  return base.ToString();
            return $"User Name: {UserName}    Age: {Age}";

        }
    }
}
