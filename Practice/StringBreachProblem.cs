using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice
{
    internal class StringBreachProblem
    {
        static void Main(string[] args)
        {
            string str = "BREACH;breach;BreachBreach"; //3
            Console.WriteLine(BreachCount(str));
        }

        public static int BreachCount(string str)
        {
            int count = 0;
            string[] arr = str.Split(";");

            for(int i = 0; i< arr.Length; i++)
            {
                if (arr[i].ToUpper().Contains("BREACH"))
                {
                    count++;
                }
            }


            return count;
        }
    }
}
