using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace C_LIbraryFullClass
{
    public class DictionaryDemo
    {
        public void Employee()
        {
            Dictionary<int, List<EmployeeDetials>> name = new Dictionary<int, List<EmployeeDetials>>()
            {
                {
                    1,new List<EmployeeDetials>()
                    {
                        new EmployeeDetials
                        {
                            id = 1,
                            name="Ashish chauhan",
                            gender="Male",
                            email="ashish12@gmail.com",
                            age=19,
                            Address = new AddressDetilas
                            {
                                Village="Rajapur",
                                Post="Padumpur",
                                City="Ghazipur",
                                State="UP",
                                 Country="India",
                                 Bank = new BankDetials
                                 {
                                     HolderName="Ashish Chauhan",
                                     AccountNumber=39125879140,
                                     IFSCNumber="SBIN011245",
                                      BankName="State Bank of India",
                                   
                                 }
                                
                            }
                            
                        },
                        new EmployeeDetials
                        {
                            id = 2,
                            name="Suraj Chauhan",
                            gender="Male",
                            email="suraj12@gmail.com",
                            age=19,
                             Address = new AddressDetilas
                            {
                                Village="Churamanpur",
                                Post="Dullhapur",
                                City="Ghazipur",
                                State="UP",
                                 Country="India",
                                 Bank = new BankDetials
                                 {
                                     HolderName="Suraj Chauhan",
                                     AccountNumber=39125879140,
                                     IFSCNumber="SBIN011245",
                                      BankName="State Bank of India",
                                 
                                 }
                            }
                        },
                        new EmployeeDetials
                        {
                            id = 3,
                            name="Shubham Chauhan",
                            gender="Male",
                            email="shubham12@gmail.com",
                            age=17,
                             Address = new AddressDetilas
                            {
                                Village="Churamanpur",
                                Post="Dullhapur",
                                City="Ghazipur",
                                State="UP",
                                 Country="India",
                                 Bank = new BankDetials
                                 {
                                     HolderName="Shubham Chauhan",
                                     AccountNumber=39125879140,
                                     IFSCNumber="SBIN011245",
                                      BankName="State Bank of India",
                                   
                                 }
                            }
                        }
                    }
                },
                {
                    2,new List<EmployeeDetials>()
                    {
                        new EmployeeDetials
                        {
                            id = 1,
                            name="Vikki Chauhan",
                            gender="Male",
                            email="vikki12@gmail.com",
                            age=17,
                             Address = new AddressDetilas
                            {
                                Village="TandaTappa",
                                Post="Chapra",
                                City="Ghazipur",
                                State="UP",
                                 Country="India",
                                 Bank = new BankDetials
                                 {
                                     HolderName="Vikki Chauhan",
                                     AccountNumber=391258791400,
                                     IFSCNumber="SBIN011245",
                                      BankName="State Bank of India",
                                    
                                 }
                            }
                        },
                        new EmployeeDetials
                        {
                            id = 2,
                            name="Abhisekh Chauhan",
                            gender="Male",
                            email="abhisekh12@gmail.com",
                            age=18,
                             Address = new AddressDetilas
                            {
                                Village="TandaTappa",
                                Post="Chapra",
                                City="Ghazipur",
                                State="UP",
                                 Country="India",
                                 Bank = new BankDetials
                                 {
                                     HolderName="Abhisekh Chauhan",
                                     AccountNumber=39125879000,
                                     IFSCNumber="UBIN012345",
                                      BankName="Union Bank of India",
                                   
                                 }
                            }
                        }
                    }
                }
            };
            foreach(var emp in name)
            {
                Console.WriteLine(emp.Key);
                foreach(var show in emp.Value)
                {
                    Console.WriteLine($"Id---> {show.id}  Name---> {show.name} Gender---> {show.gender} Email---> {show.email} Age---> {show.age}");
                    foreach(var address in emp.Value)
                    {
                        Console.WriteLine($"Village-: {address.Address.Village} Post-: {address.Address.Post} City-: {address.Address.City} State-: {address.Address.State} Country-: {address.Address.Country} ");
                        foreach(var bank in emp.Value)
                        {
                            Console.WriteLine($"Holder Name-: {bank.Address.Bank.HolderName} Account Number-: {bank.Address.Bank.AccountNumber} IFSC Code-: {bank.Address.Bank.IFSCNumber} Bank Name-: {bank.Address.Bank.BankName}");
                  
                        }
                        //Console.WriteLine("<--------------Bank Detials---------------------------->");
                    }
                    //Console.WriteLine("<-----------Address Employee-------------------------------->");
                }
                Console.WriteLine("<--------------> New Employee Added <-------------------------------->");
            }
            Console.WriteLine("<--------New Employee--------------------->");
        }
    }
    public class AshsPGCollage
    {
        public void CollegeStudent()
        {
          Dictionary<int, Model> college = new Dictionary<int, Model>()
          {
            {
                1,new Model
                {
                    Id=1,
                    Name="Anshika Chauhan",
                    Gender="Female",
                    Email="anshika10@gmail.com",
                    MobileNumber=7618801231,
                }

            },
            {
                2,new Model
                {
                    Id =2,
                    Name="Suraj Chauhan",
                    Gender="Male",
                    Email="suraj11@gmail.com",
                    MobileNumber=9119556644
                }
            },
            {
                3, new Model
                {
                    Id =3,
                    Name="Payal Chauhan",
                    Gender="Female",
                    Email="payal12@gmail.com",
                    MobileNumber=9887996655
                }
            }
          };
            foreach(var a in college)
            {
                Console.WriteLine($"Key Number-:{a.Key}");
                Console.WriteLine($"id-: {a.Value.Id} Student Name-: {a.Value.Name} Gender-: {a.Value.Gender} Email-: {a.Value.Email} Mobile Number-: {a.Value.MobileNumber}");          
               
            }
        }
       
    }
    public class EmployeeDetials
    {
        public int id { get; set; }
        public string name { get; set; }
        public int age { get; set; }
        public string gender {  get; set; }
        public string email { get; set; }
        public AddressDetilas Address { get; set; }
    }
    public class AddressDetilas
    {
        public string Village { get; set; }
        public string Post {  get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Country { get; set; }
        public BankDetials Bank { get; set; }


    }
    public class BankDetials
    {
        public long AccountNumber { get; set; }
        public string HolderName { get; set; }
        public string IFSCNumber { get; set; }
        public string BankName { get; set; }
        public List<Mobile> Mobiles { get; set; }
        
    }
    public class Mobile
    {
        public long MobileNumber { get; set; }
    }

    public class PracticseDictionary
    {
        public void ArrayDemo()
        {
            int[] a = { 1, 2, 3, 4, 2, 3, 4, 4, 5, 5, };
            Dictionary<int,int> test = new Dictionary<int,int>();
            foreach(int i in a)
            {
                if (test.ContainsKey(i))
                {
                    test[i]++;
                }
                else
                {
                    test[i] = 1;
                }
            }
            foreach (var item in test)
            {
                Console.WriteLine(item.Key + "--" + item.Value + "--" + "Dublicate");
            }
        }
        public void SearchArray()
        {
            int[] a = { 1, 2, 3, 4 };
            int[] b = {3,4,5,6};
            Dictionary<int,bool> test = new Dictionary<int,bool>();
            foreach(int i in a)
            {
                test[i]=true;
            }
            foreach(var i in b)
            {
                if (test.ContainsKey(i))
                {
                    Console.WriteLine(i+" Dublicate Number");
                }
            }
        }
        public void DublicateName()
        {
            string[] names =
       {
            "Amit", "Rohit", "Neha", "Amit", "Suman", "Rohit", "Amit"
        };

            Dictionary<string, int> nameCount = new Dictionary<string, int>();

            foreach (string name in names)
            {
                if (nameCount.ContainsKey(name))
                    nameCount[name]++;
                else
                    nameCount[name] = 1;
            }

            Console.WriteLine("Duplicate Names:");

            foreach (var item in nameCount)
            {
                if (item.Value > 1)
                {
                    Console.WriteLine(item.Key + " -> " + item.Value + " times");
                }
            }
        }

     
    }
}
