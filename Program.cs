using System;

namespace mssa_5._4._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Input the size of the square matrix : ");
            int n = int.Parse(Console.ReadLine() ?? "0");

            int[,] matrix = new int[n, n];

            Console.WriteLine("Input elements in the first matrix :");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    Console.Write($"element - [{i}],[{j}] : ");
                    matrix[i, j] = int.Parse(Console.ReadLine() ?? "0");
                }
            }

            Console.WriteLine("The matrix is :");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    Console.Write(matrix[i, j] + " ");
                }
                Console.WriteLine();
            }

            int rightDiagonalSum = 0;
            for (int i = 0; i < n; i++)
            {
                rightDiagonalSum += matrix[i, n - i - 1];
            }

            Console.WriteLine($"Addition of the right Diagonal elements is :{rightDiagonalSum}");
        }
    }
}
