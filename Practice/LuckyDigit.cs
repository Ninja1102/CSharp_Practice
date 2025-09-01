namespace Practice
{
    internal class LuckyDigit
    {
        static void Main(string[] args)
        {
            int[] q = { 40047, 40047, 40047 };
            Console.WriteLine(DigitCount(q));
        }

        public static int DigitCount(int[] arr)
        {

            //40047
            int luck = 0;

            for (int i= 0; i< arr.Length; i++)
            {
                int temp = arr[i];
                int ans = 0;
                while (temp > 0)
                {
                    int digit = temp % 10;
                    if (digit == 3 || digit == 4 || digit == 7)
                    {
                        ans++;
                    }
                    temp /= 10; 
                }

                if (ans == 3 || ans == 4 || ans == 7)
                {
                    luck++;
                }
            }
            return luck;
        }
    }
}
