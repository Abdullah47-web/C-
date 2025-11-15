using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp22
{
    internal class Human
    {
        //PROPERTIES
        public int id;
        public string name;
        protected int age;
        public string gender;


        //CONSTRUCTOR
        public Human (int id, string name, int age,string gender)
        {
            this.id = id;
            this.name = name;
            this.age = age;
            this.gender = gender;
        }

        //METHOD
        public void tellbasicinfo()
        {
            Console.WriteLine($"the name is {this.name}");
            Console.WriteLine($"the gender is {this.gender}");
        }

        public void tellallinfo()
        {
            Console.WriteLine($"the name is {this.name}");
            Console.WriteLine($"the age is {this.age}");
            Console.WriteLine($"the gender is {this.gender}");
  
        }
    }
}
