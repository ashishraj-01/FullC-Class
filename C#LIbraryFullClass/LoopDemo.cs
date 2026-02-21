using System;
using System.Collections.Generic;
using System.Text;

namespace C_LIbraryFullClass
{
    public class LoopDemo
    {
        public void ShowLoopDemo()
        {
            for(int i = 0; i < 10; i++)
            {
                if (i % 2 == 0)
                {
                    Console.WriteLine($"Even number-: {i}");
                }
                else
                {
                    Console.WriteLine($"Odd number-: {i}");
                }
            }
        }
        public void PostiveNegtiveNumber()
        {
            int n= -5;
            if( n > 0 )
            {
                Console.WriteLine($"Postive-: {n}");
            }
            else if(n<0)
            {
                Console.WriteLine($"Negative-: {n}");
            }
            else
            {
                Console.WriteLine($"Zero-: {n}");
            }

        }
        public void LargestNumber()
        {
            int a = 10;
            int b = 20;
            int largest=(a>b)? a:b;
            Console.WriteLine(largest);
        }
        public void SwapTwoNumber()
        {
            int a = 10;
            int b = 20;
            a = a + b;
            b = a - b;
            a= a - b;
            Console.WriteLine($"A-: {a} B-: {b}");
        }
        public void LeapYear()//Leap year wo hota hai jo 4 se divisible ho,lekin 100 se nahi,jab tak 400 se divisible na ho.
        {
            int year = 2025;
            if((year%4==0 && year%100 != 0)|| year%400==0)
            {
                Console.WriteLine("Leap Year");
            }
            else
            {
                Console.WriteLine("Not Leap Year");
            }
        }
        public void CheckVotingEligibilty()
        {
            int age = 19;
            if (age >= 18)
            {
                Console.WriteLine("Eligible");
            }
            else
            {
                Console.WriteLine("Not Eligible");
            }
        }
        public void SquareOfNumber()
        {
            int a = 5;
            Console.WriteLine(a*a);
        }
        public void CheckDivisible()
        {
            int a = 50;
            if (a % 5 == 0)
            {
                Console.WriteLine($"Divisible By 5-: {a}");
            }
            else
            {
                Console.WriteLine($"Not Divisible By 5-: {a}");
            }
        }
        public void ASCII()
        {
            char ch = 'Z';
            Console.WriteLine((int)ch);
        }
        public void CharacterVowel()
        {
            char ch = 'b';
            if ("aeiouAEIOU".Contains(ch))
            {
                Console.WriteLine("Vowel");
            }
            else
            {
                Console.WriteLine("Consonat");
            }
        }
        public void SimpleInterst()
        {
            int p = 700, r = 5, t = 2;
            int si = (p * r * t) / 100;
            Console.WriteLine(si);
        }
        public void AreaOfCircle()
        {
            double r = 7;
            double area = 3.14 * r * r;
            Console.WriteLine(area);
        }
        public void Multiple()
        {
            int n = 40;
            if (n % 10 == 0)
            {
                Console.WriteLine("Multiple of 10");
            }
            else
            {
                Console.WriteLine("Not Multiple of 10");
            }
        }
        public void Fahrenheit()
        {
            double c = 37;
            double f = (c * 9 / 5) + 32;
            Console.WriteLine(f);
        }
        public void EqualNumber()
        {
            int a = 10;
            int b = 11;
            if(a == b)
            {
                Console.WriteLine("Equal");
            }
            else
            {
                Console.WriteLine("Not Equal");
            }
        }
        public void PrintWord()
        {
            for(int i = 0; i < 10; i++)
            {
                Console.WriteLine("Hello World");
            }

        }
        public void SingleDigitOrDouble()
        {
            int a = 7;
            if(a >=-9 && a <= 9)
            {
                Console.WriteLine("Single Digit");
            }
            else
            {
                Console.WriteLine("Not Single Digit");
            }
        }
        public void NaturalNumber()
        {
            int n = 10;
            int sum = 0;
            for(int i =1; i<=n ; i++)
            {
                sum += i;
            }
            Console.WriteLine(sum);
        }
        public void FactorialNumber()
        {
            int n = 5, fact = 1;
            for(int i =1; i<=n; i++)
            {
                fact *= i;
            }
            Console.WriteLine(fact);
        }
        public void TableNumber()
        {
            int n = 5;
            for(int i =1; i<=10; i++)
            {
                Console.WriteLine($"{n}*{i}= {n*i}");
            }
        }
        public void ReverseNumber()
        {
            int n = 123, rev = 0;
            while( n > 0 )
            {
                rev = rev * 10 + (n % 10);
                n /= 10;
            }
            Console.WriteLine(rev);
        }
        public void PalindromeNumber()
        {
            int a = 121, temp = a, rev = 0;
            while (a > 0)
            {
                rev=rev * 10 + (a % 10);
                a /= 10;
            }
            if (temp == rev)
            {
                Console.WriteLine("Palindrome");
            }
            else
            {
                Console.WriteLine("Not Palindrome");
            }

        }
        public void PrimeNumber()
        {
            int n = 7;
            bool isPrime = true;
            for( int i =1; i<=n/2; i++)
            {
                if (n % i == 0)
                {
                    isPrime = false;
                    break;
                }
            }
            Console.WriteLine(isPrime ? "Prime":"Not Prime");
        }
        public void BetweenPrime()
        {
            for(int n =2; n<=50; n++)
            {
                bool prime = true;
                for(int i=2; i<=n/2; i++)
                {
                    if(n % i == 0)
                    {
                        prime = false;
                        break;
                    }
                }
                if (prime)
                {
                    Console.WriteLine(n);
                }
            }

        }
        public void FibonacciSeries()
        {
            int a =0, b =1, c;
            for(int i = 1;  i<=10; i++)
            {
                Console.WriteLine(a);
                c = a + b;
                a = b;
                b = c;
            }
        }
        public void CountNumber()
        {
            int n = 12345, count = 0;
            while(n > 0)
            {
                count++;
                n /= 10;
            }
            Console.WriteLine(count);
        }
        public void HCF()
        {
            int a = 12, b = 18;
            while (a != b)
            {
                if (a > b)
                {
                    a -= b;
                }
                else
                {
                    b -= a;
                }
            }
            Console.WriteLine(a);
        }
        public void LCM()
        {
            int a=12, b = 18,max=Math.Max(a,b);
            while (true)
            {
                if(max%a==0 && max%b == 0)
                {
                    Console.WriteLine(max);
                    break;
                }
                max++;
            }
        }
        public void PowerOfNumber()
        {
            int baseNum = 2, exp = 5, result = 1;
            for(int i=1; i<=exp; i++)
            {
                result*=baseNum;
            }
            Console.WriteLine(result);
        }
        public void ReverseString()
        {
            string s = "Csharp";
            string rev = "";
            for(int i=s.Length-1; i>=0; i--)
            {
                rev+=s[i];
            }
            Console.WriteLine(rev);
        }
        public void BigNumber()
        {
            int n = 4590, max = 0;
            while (n > 0)
            {
                int d = n % 10;
                if (d > max)
                {
                    max = d;
                    n /= 10;
                }
            }
            Console.WriteLine(max);
        }
    }
}
