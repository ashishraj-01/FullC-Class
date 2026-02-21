using System;
using System.Collections.Generic;
using System.Text;

namespace C_LIbraryFullClass.Oops_Class
{
    public class Polymorphisim
    {
        public void Add(int a, int b)
        {
            Console.WriteLine(a+b);
        }                                           // MethodOverloading hai ye sab
        public void Add(string name,int age)
        {
            Console.WriteLine("Name-: "+ name+"Age-: "+age);
        }

    }
    public class Animal
    {
        public virtual void Sound()
        {
            Console.WriteLine("Animal Sound");
        }
    }
    public class Dog : Animal
    {
        public override void Sound()
        {
           Console.WriteLine("Dog bark");
            //base .Sound();
        }
    }
}
