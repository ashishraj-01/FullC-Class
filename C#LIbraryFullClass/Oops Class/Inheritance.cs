using System;
using System.Collections.Generic;
using System.Text;

namespace C_LIbraryFullClass.Oops_Class
{
    public class Inheritance
    {
        public void ParentHouse()
        {
            Console.WriteLine("I am Parent Class..........");
        }
    }
    public class ChildClass:Inheritance
    {
        public void ChildHouse()
        {
            Console.WriteLine("I am Child House............");
        }
    }
}
