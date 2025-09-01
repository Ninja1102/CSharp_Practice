using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice
{
    internal class Fibonacci
    {
        static void Main(string[] args)
        {
            int[] res = Fib(5);
            foreach(int i in res)
            {
                Console.WriteLine(i);
            }
            
        }

        public static int[] Fib(int n)
        {
            int[] fibSeries = new int[n];

            if (n > 0) fibSeries[0] = 0; // first number
            if (n > 1) fibSeries[1] = 1; // second number

            for (int i = 2; i < n; i++)
            {
                fibSeries[i] = fibSeries[i-1]+fibSeries[i-2];
            }

            return fibSeries;

        }
    }
}
