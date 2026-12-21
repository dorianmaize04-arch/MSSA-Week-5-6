/* Write a program in C# Sharp to print numbers from n to 1 using recursion.
Test Data :
How many numbers to print : 10
Expected Output :
10 9 8 7 6 5 4 3 2 1

  */  
  using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("How many numbers to print: ");
        int n = Convert.ToInt32(Console.ReadLine());

        PrintNumbers(n);

        Console.WriteLine();
    }

    static void PrintNumbers(int n)
    {
        if (n <= 0)
        {
            return;
        }

        Console.Write(n + " ");

        PrintNumbers(n - 1);
    }
}