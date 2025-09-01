namespace Practice
{
    internal class MoveThePin
    {
        static void Main(string[] args)
        {
            int[] A = { 2, 1, 6, 5, 9 };
            int N = A.Length;
            int K = 2;
            Console.WriteLine(Solve(A, N, K));
        }

        public static int Solve(int[] A, int N, int K)
        {
            //int MOD = 10 ^ 9 + 7;
            Array.Sort(A);
            Array.Reverse(A);


            //if the array length < allowed number of operations then
            //We have to take array length to avoid out of bounds exception
            int take = Math.Min(N, K + 1);

            int sum = 0;
            for(int i = 0; i < take; i++)
            {
                sum += A[i];
            }

            //return sum%MOD;
            return sum;
        }
    }
}
