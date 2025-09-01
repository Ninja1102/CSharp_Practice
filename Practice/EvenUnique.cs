using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice
{
    internal class EvenUnique
    {
        static void Main(string[] args)
        {
            int[] arr = { 1, 2, 3, 1, 44, 32, 31, 1, 31, 151 };
            int[] res = EvenCheck(arr);
            foreach(int i in res)
            {
                Console.WriteLine(i);
            }
        }

        public static int[] EvenCheck(int[] arr)
        {
            HashSet<int> unique = new HashSet<int>();
            for(int i =0; i < arr.Length; i++)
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
