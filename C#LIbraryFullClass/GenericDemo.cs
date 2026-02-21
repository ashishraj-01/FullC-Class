using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace C_LIbraryFullClass
{
    public class School<T, T1>
    {
        public T name;
        public T age;
        public void ShowData(T name, T1 age)
        {
            Console.WriteLine($"Name-:{name} Age-: {age}");
        }
        public void Employee(T EmployeeName, T1 Salary)
        {
            Console.WriteLine($"Employee Name-: {EmployeeName} Salary-: {Salary}");
        }

    }
    public class FreeFire<T1, T2, T3, T4, T5>
    {
        static FreeFire()
        {
            Console.WriteLine("<-----> Hey I am Static Constrctor <----->");
        }
        public FreeFire(T1 name, T2 gender, T3 email, T4 age, T5 salary)
        {
            Console.WriteLine($"My Name--> {name}");
            Console.WriteLine($"My Gender--> {gender}");
            Console.WriteLine($"My Email--> {email}");
            Console.WriteLine($"My Age--> {age}");
            Console.WriteLine($"My Salary--> {salary}");

        }
        public void Show<T1, T2>(T1 Id, T2 name)
        {
            Console.WriteLine($"My Free Fire Id-: {Id} UserName-: {name}");
        }
        public void FullName<A1, S2, H3, I4, S5, H6>(A1 a, S2 s, H3 h, I4 i, S5 s5, H6 s6)
        {
            Console.WriteLine($"my First Name Letter-: {a}");
            Console.WriteLine($"my First Name Letter-: {s}");
            Console.WriteLine($"my First Name Letter-: {h}");
            Console.WriteLine($"my First Name Letter-: {i}");
            Console.WriteLine($"my First Name Letter-: {s}");
            Console.WriteLine($"my First Name Letter-: {h}");
        }
        public void FirstLetter(char b, char m, char w)
        {
            Console.WriteLine($"Car First Name---> {b}");
            Console.WriteLine($"Car First Name---> {m}");
            Console.WriteLine($"Car First Name---> {w}");
        }
        public void method()
        {
            string name = "Neeraj Bhai";
            foreach(var a in name)
            {
                Console.WriteLine(a);
            }
            
        }
    }
   

}
