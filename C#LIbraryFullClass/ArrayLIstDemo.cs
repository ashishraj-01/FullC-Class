using C_LIbraryFullClass.FourTypeClass;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace C_LIbraryFullClass
{
    public class ArrayLIstDemo
    {
        public void UserDetials()
        {
            ArrayList arrayList = new ArrayList();
            arrayList.Add("Hey i am arraylist");
            arrayList.Add(18);
            arrayList.Add('M');
            arrayList.Add("Hi sir i am new Employee");
            //arrayList.Remove("Hey i am arraylist");
            arrayList.Insert(2, "hello");
            arrayList.RemoveAt(0);
            foreach(var data in arrayList)
            {
                Console.WriteLine(data);
            }
        }
        public void pk()
        {
            ArrayList mp = new ArrayList()
            {
                "Ashish",
                19,
                99.50,
                'M',
                "Hii Sir I am new student..."
            };
            Console.WriteLine(mp.Contains(300));
            Console.WriteLine(mp.Contains(19));
            Console.WriteLine(mp.Contains("Ashish"));
            Console.WriteLine(mp.Count);
            Console.WriteLine(mp[0]);
            mp.RemoveAt(0);
            mp.Remove('M');
            mp.Clear();






        }
    }
  
}
