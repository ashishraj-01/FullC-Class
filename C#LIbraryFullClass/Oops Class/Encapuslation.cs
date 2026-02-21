using System;
using System.Collections.Generic;
using System.Text;

namespace C_LIbraryFullClass.Oops_Class
{
    public class Encapuslation
    {
        public Encapuslation()
        {
            Console.WriteLine("I am Default Constrouctor....");
        }
        public Encapuslation(string name,int age,long mobile)
        {
            Console.WriteLine($"Name-: {name} Age-: {age} MobileNumber-: {mobile}");
        }
        private int Balance = 5000;
        public int GetBalance()
        {
            return Balance;

        }
        
        
    }
    
       
    
}
