using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice
{
    internal class RemoveDuplicates
    {
        static void Main(string[] args)
        {
            int[] arr = { 1, 1, 3, 4, 5, 4, 5, 6, 7, 6, 8, 8, 8, 8, 9, 10, 11};
            int[] res = RemoveDup(arr);
            foreach(int i in res)
            {
                Console.Write(i+ " ");
            }
        }

        public static int[] RemoveDup(int[] arr)
        {
            HashSet<int> unique = new HashSet<int>();
            for(int i =0; i< arr.Length; i++)
            {
                unique.Add(arr[i]);
            }
            return unique.ToArray();
        }
    }
}
