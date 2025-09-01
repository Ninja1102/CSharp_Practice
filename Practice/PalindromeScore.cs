using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice
{
    internal class PalindromeScore
    {
        static void Main(string[] args)
        {
            string str = "aaaabaaaa";
            Console.WriteLine(PalindromeChecker(str));
        }

        public static int PalindromeChecker(string str)
        {
            int score = 0;
            for(int i = 0; i <= str.Length-4; i++)
            {
                if(isPalindrome(str.Substring(i, 4)))
                {
                    score += 5;
                }
            }
            for (int i = 0; i <= str.Length-5; i++)
            {
                if (isPalindrome(str.Substring(i, 5)))
                {
                    score += 10;
                }
            }
            return score;
        }

        public static bool isPalindrome(string str)
        {
            char[] ch = str.ToCharArray();
            Array.Reverse(ch);
            string ch1 = new string(ch); 
            return str == ch1;
        }
    }
}
