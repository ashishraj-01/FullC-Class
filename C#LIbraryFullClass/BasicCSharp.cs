namespace C_LIbraryFullClass
{
    public class BasicCSharp
    {
        public void ArithmaticsOperator()
        {
            int a = 50;
            int b = 2;
            Console.WriteLine(a+b);
            Console.WriteLine(a-b);
            Console.WriteLine(a*b);
            Console.WriteLine(a/b);
            Console.WriteLine(a%b);
        }
        public void AssignmentOperator()
        {
            int a = 100;
            a += 10;
            a = a + 50;
            Console.WriteLine(a);
            int b = 20;
            b -= 10;
            b = b + 50;
            Console.WriteLine(b);
            int c = 30;
            c *= 10;
            c = c / 2;
            Console.WriteLine(c);
            int d = 51;
            d %= 2;
            d = d * 10;
            d = d % 2;
            Console.WriteLine(d);

        }
        public void ComprisionOperator()
        {
            int a = 100;
            int b = 10;
            Console.WriteLine(a==b);
            Console.WriteLine(a!=b);
            Console.WriteLine(a<b);
            Console.WriteLine(a>b);
            Console.WriteLine(a<=b);
            Console.WriteLine(a>=b);
        }
        public void LogicalOperator()
        {
            int a = 100;
            Console.WriteLine(a < 99 && a < 50);
            Console.WriteLine(a < 99 || a < 110);
            Console.WriteLine(!(a < 20 && a < 101));
        }
        public void IfElse()
        {
            int a = 100;
            if(a == 100)
            {
                Console.WriteLine("This is right answer..");
            }
            else
            {
                Console.WriteLine("This is worng answer..");
            }
        }
        public void ElseIf()
        {
            string WeekName = "Month Name";
            if (WeekName == "Sunday,Monday,Tuesday,Wedendesday,Thursday,Friday,Saturday")
            {

                Console.WriteLine("Right Answer");
            }
            else if (WeekName == "This is worng answer")
            {
                Console.WriteLine("This is worng answer..");
            }
            else
            {
                Console.WriteLine("Wrong");
            }
        }
        public void NestedIf()
        {
            string MonthName = "12 Month";
            if(MonthName== "12 Month")
            {
                if (MonthName=="Wrong")
                {
                    if (MonthName== "12 Month")
                    {
                        Console.WriteLine("Correct Answer..");
                    }
                    else
                    {
                        Console.WriteLine("Worng Answer..");
                    }
                }
                else
                {
                    Console.WriteLine("Not Correct Answer....");
                }
            }
            else
            {
                Console.WriteLine("Worng Answer..");
            }
        }
        public void TernoryOperator()
        {
            int time = 20;
            string result = (time < 18) ? "Good day." : "Good evening.";
            Console.WriteLine(result);
        }
        public void SwitchCase()
        {
            int day = 5;
            switch (day)
            {
                case 1:
                        Console.WriteLine("Sunday");
                    break;
                case 2:
                    Console.WriteLine("Monday");
                    break;
                case 3:
                    Console.WriteLine("Tuesday");
                    break;
                case 4:
                    Console.WriteLine("Wedensday");
                    break;
                case 5:
                    Console.WriteLine("Thursday");
                    break;
                case 6:
                    Console.WriteLine("Friday");
                    break;
                case 7:
                    Console.WriteLine("Satarday");
                    break;
                default:
                    Console.WriteLine("Not this match week name.......");
                    break;
            }
        }
        public void WhileLoop()
        {
            int i = 0;
            while (i<= 10)
            {
                Console.WriteLine(i);
                i++;
            }
        }
        public void DoWhileLoop()
        {
            int i = 1;
            do
            {
                Console.WriteLine(i);
                i++;
            }
            while (i<= 10);
        }
        public void ForLoop()
        {
            for(int i = 0; i<= 10; i++)
            {
                Console.WriteLine(i);
            }
        }
        public void LoopTringle()
        {
            for(int i =0; i<= 10; i++)
            {
                for(int j = 0; j<= i; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
        }
        public void StringForeach()
        {
            string[] cars = { "BMW", "TATA", "HONDA", "SUJZKI" };
            foreach(string s in cars)
            {
                Console.WriteLine(s);
            }
        }
        public void ArrayNumber()
        {
            int[] number = { 1, 2, 3, 4, 5, 6, 7 };
            Console.WriteLine(number[0]);
        }
        public void ArrayString()
        {
            string[] name = { "Ashish", "Anant", "Aman", "Neeraj" };
            for(int i = 0; i < name.Length; i++)
            {
                Console.WriteLine(name[i]);
            }

        }
        public void ArraySort()
        {
            int[] num = { 5, 6, 9, 8, 2, 3, 4, 8, 9, 5, 6, 4, 7, 8, 5, 6, 8, 6, 5, };
            Console.WriteLine(num[0]);
            Console.WriteLine(num.Max());
            Console.WriteLine(num.Min());
            Console.WriteLine(num.Count());
            Console.WriteLine(num.Average());
            Console.WriteLine(num.Sum());
            Array.Sort(num);
            //num.Sort();
            foreach (int i in num)
            {
                Console.WriteLine(i);
            }
        }
        public void MultiDimentionalArray()
        {
            int[,] number = { { 1, 2, 6 }, { 6, 5, 7 } };
            Console.WriteLine(number[0,1]);
        }
        public void MultiNumber()
        {
            int[,] numbers = { { 1, 4, 2 }, { 3, 6, 8 } };

            for (int i = 0; i < numbers.GetLength(0); i++)
            {
                for (int j = 0; j < numbers.GetLength(1); j++)
                {
                    Console.WriteLine(numbers[i, j]);
                }
            }
        }
        public void DimetionalArrarythree()
        {
            int[,,] numbers =
            {
                {
                    {1,2,3 },
                    {2,3,5 }
                },
                {
                    { 2,5,8},
                    { 3,6,9}
                }
            };
            for (int i = 0; i < numbers.GetLength(0); i++)
            {
                for (int j = 0; j < numbers.GetLength(1); j++)
                {
                    for (int k = 0; k < numbers.GetLength(2); k++)
                    {
                        Console.Write(numbers[i, j, k] + " ");
                    }
                    Console.WriteLine();
                }
                Console.WriteLine("--------");
            }
        }
      
    }
}
