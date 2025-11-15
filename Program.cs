namespace ConsoleApp22
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //OOP
            //CLASS
            //OBJECTS
            //CONSTRUCTORS
            //INHERITANCE
            //CONSTRUCTOR INHERITANCE
            //ACCES MODIFIERS


            //==========================HUMAN========================================

            //Human h1 = new Human(1, "Ahmed", 22, "Male");
            //h1.tellbasicinfo();
            //h1.tellallinfo();



            //==========================EMPLOYEE=============================================
            Employee e1 = new Employee(1, "Ali", 24, "male", "ali@gmail.com", "ABC", 50000);
            e1.tellbasicinfo();
            e1.tellempinfo();
        }
    }
}
