using System;
using System.Collections.Generic;
using System.Text;

namespace C_LIbraryFullClass
{
    public class ShortedListDemo
    {
        public void ShowEmployee()
        {
            SortedList<int, string> keyValuePairs = new SortedList<int, string>()
            {
                {1,"Oppp" }, {2,"Realme"},{3,"Redmi"},{4,"Infinixe"},{5,"Motorola"},{6,"Oneplus"},{7,"Iphone"},{8,"Samsung Ultra"},{9,"Nokiya"},{14,"Lava"}
            };
            keyValuePairs.Add(10, "Mobile");
            keyValuePairs.Add(11, "Laptop");
            keyValuePairs.Add(12, "IPhone");
            keyValuePairs.Add(13, null);
            foreach (var i in keyValuePairs)
            {
                Console.WriteLine($"My Product---> {i}");
            }
        }
    }
}
