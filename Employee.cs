using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp22
{
    internal class Employee : Human

    {
        //PROPERTIES
        public string email;
        public string companyname;
        private int salary;

        //CONSTRUCTOR
        public Employee(int id, string name, int age, string gender, string email, string companyname,int salary):base(id,name,age,gender)
        {
            this.email = email;
            this.companyname = companyname;
            this.salary = salary;
                
        }
        //METHOD
        public void tellempinfo()
        {
            tellallinfo();
            Console.WriteLine($"the email is {this.email}");
            Console.WriteLine($"the companyname is {this.companyname}");
            Console.WriteLine($"the salary is {this.salary}");

        }
    }
}
