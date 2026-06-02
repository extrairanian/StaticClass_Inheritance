using System;
using System.Collections.Generic;
using System.Text;

namespace StaticClass_Inheritance
{
    class Child : Parent
    {
        public int Multiple(int a, int b)
        {
            return a + b;
        }
        public Child()
        {
            Console.WriteLine("Public Constroctor....");
        }
        static Child()
        {
            Console.WriteLine("Static Class....");
        }
    }
}
