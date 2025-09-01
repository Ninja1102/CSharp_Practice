using System;

namespace Practice
{
    internal class FirstWordWithMostOccurences
    {
        static void Main(string[] args)
        {
            string str = "Orange;aPple;orange;orange;apple;orange;orange;banana;APPLE;apple;apple;apple;orange";
            Console.WriteLine(MostOccured(str));
        }

        public static string MostOccured(string str)
        {
            string[] arr = str.Split(";");

            Dictionary<string, int> freq = new Dictionary<string, int>();
            for(int i =0; i < arr.Length; i++)
            {
                if (freq.ContainsKey(arr[i].ToUpper()))
                {
                    freq[arr[i].ToUpper()]++;
                }
                else
                {
                    freq.Add(arr[i].ToUpper(), 1);
                }
            }

            //orange:6 . apple:6
            int count = 0;
            string fruits = "";

            foreach (var kvp in freq)
            {
                if(kvp.Value > count)
                {
                    count = kvp.Value;
                    fruits= kvp.Key;
                }

            }
            
            //Console.WriteLine(count);
            //string fruits = "";

            //foreach(var kvp in freq)
            //{
            //    if(kvp.Value == count)
            //    {
            //        fruits = kvp.Key;
            //        break;
            //    }
            //}

            return fruits;
        }
    }
}
