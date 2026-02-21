using System;
using System.Collections.Generic;
using System.Text;

namespace C_LIbraryFullClass.FourTypeClass
{
    public abstract class Car
    {
        public abstract void ShowOwner();
       
    }
    public class Owner:Car
    {
        public override void ShowOwner()
        {
            Console.WriteLine("Hey I am first Owner in Car and Bike....");
        }
    }
}
