using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice
{
    internal class PalindromeII
    {
        static void Main(string[] args)
        {
            string str = "ABCA";
            Console.WriteLine(Palindrome2(str));
        }

        public static bool Palindrome2(string str)
        {
            
            if (PalindromeCheck(str)) return true;

            for(int i =0; i < str.Length; i++)
            {
                string changed = str.Remove(i, 1);
                if (PalindromeCheck(changed)) return true;
            }
            return false;
        }

        public static bool PalindromeCheck(string s)
        {
            char[] ch = s.ToCharArray();
            Array.Reverse(ch);
            string s1 = new string(ch);
            return s1.ToLower() == s.ToLower();
        }
    }
}
