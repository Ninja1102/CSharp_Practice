using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice
{
    internal class Factorial
    {
        static void Main(string[] args)
        {
            Console.WriteLine(GenerateFact(5));
        }

        public static int GenerateFact(int n)
        {
            if (n == 0)
            {
                return 0;
            }
            else if (n == 1)
            {
                return 1;
            }
            else
            {
                int tot = 1;
                for (int i = 1; i <= n; i++)
                {
                    tot *= i;
                }
                return tot;
            }
        }
    }
}
