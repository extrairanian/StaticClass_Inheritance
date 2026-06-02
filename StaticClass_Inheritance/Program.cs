using System.Security.Cryptography.X509Certificates;

namespace StaticClass_Inheritance
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Parent.name = "Hojjat";
            Console.WriteLine(Parent.name);
            Parent.lastname = "Mahmudian";
            Console.WriteLine(Parent.lastname);
            Parent p1 = new Parent();
            Console.WriteLine(p1.Sum(14, 50));
            Console.WriteLine(p1.Sum(45, 4));
            Console.WriteLine(p1.Minus(15,15));
            Child child1 = new Child();
            Console.WriteLine(child1.Multiple(50, 50));
            Console.WriteLine(child1.Sum(14, 98));
            Child child2 = new Child();
            Child child3 = new Child();
            Child child4 = new Child();
            Child child5 = new Child();
            Console.ReadKey();

        }
    }
}
