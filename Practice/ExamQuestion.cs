using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice
{
    internal class ExamQuestion
    {
        public static void Main(string[] args)
        {
            // Example inputs
            Console.WriteLine(MinOperations(1, "z", 2));      // Output: 1
            Console.WriteLine(MinOperations(3, "ejx", 3));    // Output: 2
            Console.WriteLine(MinOperations(4, "ifeu", 3));   // Output: 4
        }

        public static int MinOperations(int N, string S, int K)
        {
            string subStr;
            StringBuilder specialStr = new StringBuilder();

            if (N <= K)
            {
                subStr = S.Substring(0, 1);
            }
            else
            {
                subStr = S.Substring(0, 2);
            }

            for (int i = 0; i < K; i++)
            {
                specialStr.Append(subStr);
            }

            int maxLen = Math.Max(N, specialStr.Length);
            int diff = 0;

            for (int i = 0; i < maxLen; i++)
            {
                char s1 = i < N ? S[i] : '0';
                char s2 = i < specialStr.Length ? specialStr[i] : '0';

                if (s1 != s2) diff++;
            }

            return diff;
        }
    }
}
