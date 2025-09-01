using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice
{
    internal class ExceptionHandling
    {
        static void Main(string[] args)
        {
            string ph = "8608036495";
            try
            {
                Handler(ph);
            } 
            catch(Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

        public static void Handler(string phoneNumber) 
        {
            if(phoneNumber.Length != 10)
            {
                throw new ArgumentException("You have entered less than 10 digits.");
            }

            char[] ch = phoneNumber.ToCharArray();
            for(int i =0; i < ch.Length; i++)
            {
                if (ch[i] < '0' || ch[i] > '9')
                {
                    throw new ArgumentException("You have entered a character instead of a digit");
                }
            }

            Console.WriteLine("Phone Number is valid");
        }
    }
}
