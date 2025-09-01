using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice
{
    internal class ArrayManipulation
    {
        static void Main(string[] args)
        {
            int[] arr = {-1, -2,  -3, 6, 8, 9};
            int[] res = SquaredArray(arr);
            foreach (int i in res)
            {
                Console.WriteLine(i);
            }
            
        }

        public static int[] SquaredArray(int[] array)
        {
            int[] newArr = new int[array.Length];
            for(int i = 0; i < array.Length; i++)
            {
                if (array[i] < 0)
                {
                    int val = (int)Math.Pow(array[i], 2);
                    newArr[i] = val;
                }
                else
                {
                    newArr[i] = array[i];
                }
            }
            return newArr;
        }
    }
}
