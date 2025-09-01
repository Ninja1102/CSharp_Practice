using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice
{
    internal class SecondLargestNumber
    {
        static void Main(string[] args)
        {
            int[] arr = { 10, 30, 88, 2, 40, 199, 398, 55 };
            int[] arr2 = { 10, 99, 97, 98, 90, 40, 29 };
            Console.WriteLine("\nLargest Element: "+SecondLargest(arr));
            Console.WriteLine("\nLargest Element: "+SecondLargest(arr2));
        }

        public static int SecondLargest(int[] arr)
        {
            Array.Sort(arr);
            foreach (int i in arr)
            {
                Console.Write(i + " ");
            }
            int len = arr.Length - 1;



            return arr[len - 1];

            //var res = arr.OrderByDescending(x => x).ToArray();
            //return res[1];
        }
    }
}
