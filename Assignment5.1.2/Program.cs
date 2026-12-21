/* 
Write a program in C# Sharp to create a function to calculate the sum of the individual digits of a given number.

Test Data :

Enter a number: 1234

Expected Output :

The sum of the digits of the number 1234 is : 10 */
using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter a number: ");
        int number = Convert.ToInt32(Console.ReadLine());

        int result = SumDigits(number);

        Console.WriteLine($"The sum of the digits of the number {number} is : {result}");
    }

    static int SumDigits(int number)
    {
        int sum = 0;

        while (number != 0)
        {
            int digit = number % 10;

            sum += Math.Abs(digit);

            number = number / 10;
        }

        return sum;
    }
}