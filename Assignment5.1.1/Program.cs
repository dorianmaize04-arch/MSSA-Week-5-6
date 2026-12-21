using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter an integer: ");
        int x = Convert.ToInt32(Console.ReadLine());

        bool result = IsPalindrome(x);

        Console.WriteLine(result);
    }

    static bool IsPalindrome(int x)
    {
        string number = x.ToString();

        for (int i = 0; i < number.Length / 2; i++)
        {
            if (number[i] != number[number.Length - 1 - i])
            {
                return false;
            }
        }

        return true;
    }
}