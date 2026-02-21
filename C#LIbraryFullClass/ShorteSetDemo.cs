using System;
using System.Collections.Generic;
using System.Text;

namespace C_LIbraryFullClass
{
    public class ShorteSetDemo
    {
        public void ShowInformation()
        {
            var Student = new SortedSet<string>()
            {
                "Ashish","Suraj","Abhisekh","Ashish","Vishal","Vikki","Suraj","Vishal"
            };
            Student.Add("Neeraj");
            foreach (var item in Student)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("Enter Student name Delete:-");
            string s = Console.ReadLine();
            Student.Remove(s);
            Console.WriteLine("After Delete:-");
            foreach (var item in Student)
            {
                Console.WriteLine(item);
            }
        }
    }
}
