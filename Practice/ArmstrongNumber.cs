using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice
{
    internal class ArmstrongNumber
    {
        static void Main(string[] args)
        {
            Console.WriteLine(ArmstrongNumberGenerate(222));
        }

        public static int ArmstrongNumberGenerate (int number)
        {
            int len = number.ToString().Length;
            int armNumber = 0;
            while(number > 0)
            {
                armNumber += (int)Math.Pow((number%10),len);
                number /= 10;
            }
            return armNumber;
        }
    }
}
