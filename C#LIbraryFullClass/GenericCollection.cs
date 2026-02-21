using System;
using System.Collections.Generic;
using System.Text;

namespace C_LIbraryFullClass
{
    public class GenericCollection
    {
        public void ShowUserDetials()
        {
            List<string> list = new List<string>();
            list.Add("Ashish");
            list.Add("Anant");
            list.Add("Rupesh");
            list.Add("Suraj");
            list.Add("Vikki");
            list.Add("Abhisekh");
            foreach(string item in list)
            {
                Console.WriteLine(item);
            }
        }
        public void ShowUserNumber()
        {
            List<int> number = new List<int>()
            {
                2,5,8,6,3,56,65,56,5,2,5,6,45,2000,45,5,6,25,64,100,268,126,5
            };
            number.Sort();           
            foreach(int item in number)
            {
                Console.WriteLine(item);
            }        
        }
    }
    public class ListStudent<S,I,L>  // S ka matlab string, I ka matlab int, L ka matlab long.
    {
        public void ShowStudent(S student,I Age,L MobileNumber)
        {         
            Console.WriteLine($"I am new Student---> {student} Age---> {Age} Mobile---> {MobileNumber}");
        }
    }

}