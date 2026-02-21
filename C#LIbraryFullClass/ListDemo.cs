using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace C_LIbraryFullClass
{
    public class ListDemo
    {
        public void StudentDetials()
        {
          List<Model> models = new List<Model>()
          {
              new Model
              {
                  Id=1,
                  Name="Ashish Chauhan",
                  Gender="Male",
                  Email="ashish13@gmail.com",
                  MobileNumber=7618801506
              },
              new Model
              {
                  Id=2,
                  Name="Suraj Chauhan",
                  Gender="Male",
                  Email="suraj14@gmail.com",
                  MobileNumber=8855332266

              },
              new Model
              {
                  Id=3,
                  Name="Aanant Chauhan",
                  Gender="Male",
                  Email="anant15@gmail.com",
                  MobileNumber=7678023244
              },
              new Model
              {
                  Id=4,
                  Name="Vishal Chauhan",
                  Gender="Male",
                  Email="vishal16@gmail.com",
                  MobileNumber=9119886655
              }
          };
            models.Add(new Model
            {
                Id = 5,
                Name="Vikki Chauhan",
                Gender="Male",
                Email="vikki13@gmail.com",
                MobileNumber=7618845656,                    
            });
            foreach (Model model in models)
            {
                Console.WriteLine($"Id-: {model.Id} Student Name-: {model.Name} Gender-: {model.Gender} Email-: {model.Email} Mobile Number-: {model.MobileNumber}");
            }
        }
        public void EmployeeList()
        {
            List<string> list = new List<string>()
            { "Ashish","Alok",null,"hello" };
            foreach (var item in list) 
            {
                Console.WriteLine(item);
            }
        }
        public void EvenList()
        {
            List<int> rk = new List<int>()
            {
                1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13
            };
            foreach (var item in rk)
            {
                if (item % 2 == 0)
                {
                    Console.WriteLine($"Even-: {item}");
                }
                else
                {
                    Console.WriteLine($"Odd-: {item}");
                }
            }           
        }
        public void ShowName()
        {
            string name = "Abhisekh";

            foreach (var i in name)
            {

                Console.WriteLine(i);
            }
        }
        public void DublicateString()
        {
           
        }
    }

}
