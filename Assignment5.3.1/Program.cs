/*  You have a long flowerbed in which some of the plots are planted, and some are not. However, flowers cannot be planted in adjacent plots.

Given an integer array flowerbed containing 0's and 1's, where 0 means empty and 1 means not empty, and an integer n, return true if n new flowers can be planted in the flowerbed without violating the no-adjacent-flowers rule and false otherwise.

Example 1:

Input: flowerbed = [1,0,0,0,1], n = 1

Output: true

Example 2:

Input: flowerbed = [1,0,0,0,1], n = 2

Output: false */
using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter the flowerbed (separated by spaces): ");
        string input = Console.ReadLine() ?? "";

        string[] values = input.Split(' ',
            StringSplitOptions.RemoveEmptyEntries);

        int[] flowerbed = new int[values.Length];

        for (int i = 0; i < values.Length; i++)
        {
            flowerbed[i] = Convert.ToInt32(values[i]);
        }

        Console.Write("How many flowers do you want to plant? ");
        int n = Convert.ToInt32(Console.ReadLine());

        bool result = CanPlaceFlowers(flowerbed, n);

        Console.WriteLine(result);
    }

    static bool CanPlaceFlowers(int[] flowerbed, int n)
    {
        if (n == 0)
        {
            return true;
        }

        for (int i = 0; i < flowerbed.Length; i++)
        {
            if (flowerbed[i] == 0)
            {
                bool leftEmpty = (i == 0 ||
                                  flowerbed[i - 1] == 0);

                bool rightEmpty = (i == flowerbed.Length - 1 ||
                                   flowerbed[i + 1] == 0);

                if (leftEmpty && rightEmpty)
                {
                    flowerbed[i] = 1;
                    n--;

                    if (n == 0)
                    {
                        return true;
                    }
                }
            }
        }

        return false;
    }
}