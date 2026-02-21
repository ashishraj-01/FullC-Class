using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace C_LIbraryFullClass
{
    public class StackDemo
    {
        public void ShowStack()
        {
            Stack<int> name = new Stack<int>();
            name.Push(0);
            name.Push(1);
            name.Push(2);
            name.Push(3);
            name.Push(4);
            name.Push(5);
            foreach (var i in name)
            {
                Console.WriteLine(i);
            }
        }
    }
    public class QueueDemo
    {
        public void ShowQueue()
        {
            Queue<int> ar = new Queue<int>();
            ar.Enqueue(1);
            ar.Enqueue(2);
            ar.Enqueue(3);
            ar.Enqueue(4);
            ar.Enqueue(5);
            ar.Enqueue(6);
            ar.Enqueue(7);
            foreach(var i in ar)
            {
                Console.WriteLine(i);
            }
        }
    }
}
