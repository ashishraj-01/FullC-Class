using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Text;

namespace C_LIbraryFullClass
{
    public class hastableDemo
    {
        public void hastable()
        {
            Hashtable numberNames = new Hashtable();
            numberNames.Add(1, "One"); 
            numberNames.Add(2, "Two");
            numberNames.Add(3, "Three");
           
         
            foreach(DictionaryEntry dictionaryEntry in numberNames)
            {
                Console.WriteLine(dictionaryEntry);
            }
        }
        public void show()
        {
            Hashtable hashtable = new Hashtable();
            hashtable.Add(101, "hi");
            hashtable.Add(5,"hii");
            foreach(DictionaryEntry dictionaryEntry in hashtable)
            {
                Console.WriteLine(dictionaryEntry);
            }
        }
        public void mp()
        {
            Hashtable hashtable1 = new Hashtable()
            {
                {1,"Hey I am first key" },
                {"Hello",2 }
            };
            foreach(DictionaryEntry a in hashtable1)
            {
                Console.WriteLine(a);
            }
        }
      
        
    }
}
