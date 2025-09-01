namespace Practice
{
    internal class Anagrams
    {
        static void Main(string[] args)
        {
            string s1 = "Voices rant on";
            string s2 = "Conversation";
            Console.WriteLine(CheckAnagrams(s1, s2) ? "Anagrams" : "Not Anagrams");
        }

        public static bool CheckAnagrams(string s1, string s2)
        {
            string res1 = s1.ToLower().Replace(" ", "");
            string res2 = s2.ToLower().Replace(" ", "");

            if (res1.Length != res2.Length) 
            { 
                return false; 
            }

            char[] ch1 = res1.ToCharArray();
            char[] ch2 = res2.ToCharArray();

            Array.Sort(ch1);
            Array.Sort(ch2);

            Console.WriteLine(ch1);
            Console.WriteLine(ch2);

            for (int i = 0; i < ch1.Length; i++)
            {
                if (ch1[i] != ch2[i])
                {
                    return false;
                }
            }

            return true;
        }
    }
}
