using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace C_LIbraryFullClass
{
    public class Parameter_Method
    {
        public void Add(int a, int b)
        {
            Console.WriteLine(a+b);
        }
        public void Add(string name , string last,string gender)
        {
            Console.WriteLine("hey i am new ");
        }
        public void Add(string fname,string lname)
        {
            Console.WriteLine(fname+lname);
        }
        public void Add(string name ,int age)
        {
            Console.WriteLine("Name-: "+name+"Age-: "+age);
        }
        public void ParameterMethod(string name )
        {
            name = name.ToLower();
            Console.WriteLine(name+" Chauhan");
        }
        public void Parameter(string name , int age, string gender)
        {
            Console.WriteLine($"My name is-: {name} My Age-: {age} Gender-: {gender}");
        }
        public void CountryName(string country="No Country")
        {
            country = country.ToUpper();
            Console.WriteLine("Country Name is-: " + country);
        }
        public int ShowData(int x )
        {
            int a = x + 7;
            return a;         
        }
        public string GetName(string name)
        {
           return name + " Chauhan";

        }
        public bool IsPrime(int n)
        {
            for(int i=2; i<n; i++)
                if (n % 1 == 0)
                    return true;
                   return false;               
        }       

    }
}
