using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice
{
    internal class CountOccurrences
    {
        static void Main(string[] args)
        {
            string str = "MynameisDavidHaripriyaJohnsHaripriyaHaripriyaHaripriya";
            string word = "Haripriya";
            Console.WriteLine(occurence(str, word));
        }

        public static int occurence(string str, string word)
        {
            //string[] s = str.Split(" ");
            int count = 0;
            for(int i = 0; i< str.Length - word.Length + 1; i++)
            {
                if (str.Substring(i, word.Length).Equals(word))
                {
                    count++;
                    i += word.Length - 1;
                    //Console.WriteLine(str[i]);
                }
            }
            return count;
        }
    }
}
