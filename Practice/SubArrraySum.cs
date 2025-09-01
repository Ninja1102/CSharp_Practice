using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice
{
    internal class SubArrraySum
    {
        static void Main(string[] args)
        {
            int[]  arr = { 1, 5, 4, 2, 9, 9, 9 };
            int K = 3;
            Console.WriteLine(MaxArr(arr, K));
        }

        public static int MaxArr(int[] arr, int K)
        {
            int sum = 0;
            
            for(int i =0; i < arr.Length - K +1; i++)
            {
                
                int[] newArr = new int[K];
                for (int j =i; j < i+K; j++)
                {
                    newArr[j - i] = arr[j];
                }

                if (CheckUnique(newArr, K))
                {
                    int calSum = 0;
                    foreach (int d in newArr)
                    {
                        calSum += d;
                    }
                    if(calSum > sum)
                    {
                        sum = calSum;
                    }
                    
                }
            }

            return sum;
        }

        public static bool CheckUnique(int[] arr, int K)
        {
            HashSet<int> set = new HashSet<int>();

            foreach (int i in arr)
            {
                set.Add(i);
            }
            return set.Count == K;
        }
    }
}