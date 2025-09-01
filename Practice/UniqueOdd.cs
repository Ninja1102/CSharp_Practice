using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice
{
    internal class UniqueOdd
    {
        static void Main(string[] args)
        {
            int[] arr = { 3, 4, 5, 5, 7, 7, 7, 7, 1, 3, 3, 15};
            int[] res = FilterUniqueOdd(arr);
            foreach(int i in res)
            {
                Console.WriteLine(i);
            }
        }

        public static int[] FilterUniqueOdd(int[] arr)
        {
            HashSet<int> unique = new HashSet<int>();

            for(int i =0; i< arr.Length; i++)
            {
                if (arr[i] % 2 != 0)
                {
                    unique.Add(arr[i]);
                }
            }
            return unique.ToArray();
        }
    }
}
