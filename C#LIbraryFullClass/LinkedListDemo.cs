using System;
using System.Collections.Generic;
using System.Text;

namespace C_LIbraryFullClass
{
    public class LinkedListDemo
    {
        public void Data()
        {
            LinkedList<string > list = new LinkedList<string>();
            list.AddFirst("a");
            list.AddFirst("b");
            list.AddLast("c");
            LinkedListNode<string> node = list.Find("b");
            list.AddBefore(node,"Before");
            list.AddAfter(node, "After");
          
            foreach(string item in list)
            {
                Console.WriteLine(item);
            }
        }
    }
}
