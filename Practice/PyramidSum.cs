using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice
{
    internal class PyramidSum
    {
        static void Main(string[] args)
        {
            int[] arr = { 1, 2, 3, 4, 5 };
            //1 2 3 4 5
            //3 5 7 9
            //8 12 16
            //20 28
            //48
            Console.WriteLine(ArraySum(arr));   //48
        }

        public static int ArraySum(int[] arr)
        {
            int[] current = arr;

            while (current.Length > 1)
            {
                int[] next = new int[current.Length - 1];
                for(int i = 0; i< next.Length; i++)
                {
                    next[i] = current[i] + current[i + 1];
                }
                current = next;
            }

            return current[0];
        }
    }
}
