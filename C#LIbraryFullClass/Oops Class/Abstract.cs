using System;
using System.Collections.Generic;
using System.Text;

namespace C_LIbraryFullClass.Oops_Class
{
    public abstract class Abstract
    {
        public abstract void ShowData();
    }
    public class Employee : Abstract
    {
        public override void ShowData()
        {
            Console.WriteLine("I am Freser Employee...........");
        }
    }
}
