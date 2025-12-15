using System;

class Program
{
    static void Main()
    {
        int[][] MyArr = new int[][]
        {
            new int[] { 1, 3, 5, 7, 9 },
            new int[] { 0, 2, 4, 6 },
            new int[] { 11, 22 }
        };

        for (int i = 0; i < MyArr.Length; i++)
        {
            int sum = 0;

            for (int j = 0; j < MyArr[i].Length; j++)
            {
                Console.Write(MyArr[i][j] + " ");
                sum += MyArr[i][j];
            }

            Console.WriteLine();
            Console.WriteLine("Sum = " + sum);
            Console.WriteLine("---end---");
        }
    }
}
