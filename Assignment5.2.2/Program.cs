/* Write a program in C# Sharp to print the first n natural number using recursion.
Test Data :
How many numbers to print : 10
Expected Output :
1 2 3 4 5 6 7 8 9 10 */
using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("How many numbers to print: ");
        int n = Convert.ToInt32(Console.ReadLine());

        PrintNumbers(1, n);

        Console.WriteLine();
    }

    static void PrintNumbers(int current, int n)
    {
        if (current > n)
        {
            return;
        }

        Console.Write(current + " ");

        PrintNumbers(current + 1, n);
    }
} 