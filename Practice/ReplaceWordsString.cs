using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice
{
    internal class ReplaceWordsString
    {
        static void Main(string[] args)
        {
            string s = "i love cats cats";
            string word = " ";
            string rep = "";
            Console.WriteLine(ReplaceWords(s, word, rep));
        }

        public static string ReplaceWords(string str, string oldWord, string newWord)
        {
            if (!str.Contains(oldWord))
            {
                return str;
            }
            else
            {
                string res = str.Replace(oldWord, newWord);
                return res;
            }
        }
    }
}
