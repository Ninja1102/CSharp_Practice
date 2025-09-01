using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice
{
    internal class ArrayManipulation1
    {
        static void Main(string[] args)
        {
            //N = 5
            //A = [1, 2, 3, 4, 5]
            //B = [1, 4, 3, 2, 5]
            int[] A = { 1, 2, 3, 4, 5, 6 };
            int[] res = ReverseSecond(A);
            foreach(int i in res)
            {
                Console.WriteLine(i);
            }

        }

        public static int[] ReverseSecond(int[] A)
        {
            Stack<int> s = new Stack<int>();
            int[] B = new int[A.Length];

            //Arrays will have 0-Based indexing, so we are adding elements with odd-index to stack
            for(int i = 1; i < A.Length; i+=2)
            {
                s.Push(A[i]);
            }

            // to create the required array --> in the even index the elements are kept same
            // in odd index the elements are added after popping from stack (reverses)
            for(int i =0; i<A.Length; i++)
            {
                if(i%2 == 0)
                {
                    B[i] = A[i];
                }
                else
                {
                    B[i] = s.Pop();
                }
            }
            return B;
        }
    }
}
