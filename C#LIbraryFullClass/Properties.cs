using C_LIbraryFullClass;
using System;
using System.Collections.Generic;
using System.Text;

namespace C_LIbraryFullClass
{
    public class Model
    {
        public int Id { get; set;}
        public string Name { get; set;}
        public string Gender { get; set;}
        public string Email { get; set;}
        public long MobileNumber { get; set;}
        public EmployeeAddress EmployeeAddress { get; set;}
    }
    public class EmployeeAddress
    {
        public string VillageName { get; set; }
        public string Post {  get; set;}
        public string Block {  get; set;}
        public int PicCode { get; set;}
        public string District { get; set;}
        public string State { get; set;}

    }

}
public class StudentModelDemo
{
    public void ShowStudentaData()
    {
        List<Model> student = new List<Model>()
        {
            new Model()
            {
                 Id=1,
                 Name="Ashish chauhan",
                  Gender="Male",
                  Email="ashish01@gmail.com",
                  MobileNumber=7618885012,
                  EmployeeAddress=new EmployeeAddress()
                  {
                      VillageName="Rajapur",
                      Post="Padumpur Ramrai",
                      PicCode=275203,
                      Block="Jakhaniyan",
                      District="Ghazipur",
                      State="UP"
                  },
            
            },
            new Model()
            {
                Id=2,
                Name="Vikki chauhan",
                Gender="Male",
                Email="vikki01@gmail.come",
                MobileNumber=9795999550,
                EmployeeAddress = new EmployeeAddress()
                {
                    VillageName="TandvaTappa",
                    Post="Jalalabad",
                    PicCode=275202,
                    Block="Jakhaniyan",
                    District="Ghazipur",
                    State="UP"
                }
            },
            new Model()
            {
                Id=3,
                Name="Suraj chauhan",
                Gender="Male",
                Email="suraj01@gmail.com",
                MobileNumber=9895999102,
                EmployeeAddress = new EmployeeAddress
                {
                    VillageName="Churamanpur",
                    Post="Dullhapur",
                    PicCode=275202,
                    Block="Jakhaniyan",
                    District="Ghazipur",
                    State="UP"
                }
            }
            
        };
        foreach(Model model in student)
        {
            Console.WriteLine($"Id-: {model.Id} Name-: {model.Name} Gender-: {model.Gender} Email-: {model.Email} Mobile Number-: {model.MobileNumber}");            
        }
    }
}
