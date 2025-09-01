using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Practice
{
    internal class StringManipulation
    {
        static void Main(string[] args)
        {
            string str1 = "1223334444";
            string str2 = "432";
            Console.WriteLine(RemoveOccurences(str1, str2));
        }

        public static string RemoveOccurences(string str1, string str2)
        {
            Dictionary<char, int> freq = new Dictionary<char, int>();

            foreach(char ch in str2)
            {
                if (freq.ContainsKey(ch))
                {
                    freq[ch]++;
                }
                else
                {
                    freq[ch] = 1;
                }
            }

            //Console.WriteLine(freq.TryGetValue('4', out int count) ? "Exists" : "Doesn't Exist");
            //Console.WriteLine(freq.Count);
            //foreach(var f in freq)
            //{
            //    Console.WriteLine(f.Value);
            //}
            

            StringBuilder sb = new StringBuilder();
            foreach(char ch in str1)
            {
                if(freq.ContainsKey(ch) && freq[ch] > 0)
                {
                    freq[ch]--;
                }
                else
                {
                    sb.Append(ch);
                }
            }

            return sb.ToString();
        }
    }
}
