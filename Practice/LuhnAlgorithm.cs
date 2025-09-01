using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice
{
    internal class LuhnAlgorithm
    {
        static void Main(string[] args)
        {
            string number = "4532015112830366";
            Console.WriteLine(LuhnAlgoChecker(number));
        }

        public static bool LuhnAlgoChecker(string number)
        {
            if (number.Length != 16) return false;

            char[] ch = number.ToCharArray();
            int sum = 0;
            bool alternate = false;

            for(int i = ch.Length - 1; i >= 0; i--)
            {
                if (ch[i] < '0' || ch[i] > '9') return false;
                int digit = ch[i] - '0';
                if (alternate)
                {
                    digit *= 2;
                    if(digit > 9)
                    {
                        digit -= 9;
                    }
                }
                sum += digit;
                alternate = !alternate;
            }

            return sum % 10 == 0;
        }
    }
}
