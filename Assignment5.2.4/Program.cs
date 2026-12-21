/*  Write a program in C# Sharp to check whether a given string is Palindrome or not using recursion.
Test Data :
Input a string : RADAR
Expected Output :
The string is Palindrome. */ 

using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Input a string: ");
        string s = Console.ReadLine() ?? "";

        bool result = IsPalindrome(s, 0, s.Length - 1);

        if (result)
        {
            Console.WriteLine("The string is Palindrome.");
        }
        else
        {
            Console.WriteLine("The string is not Palindrome.");
        }
    }

    static bool IsPalindrome(string s, int left, int right)
    {
        
        if (left >= right)
        {
            return true;
        }

    
        if (s[left] != s[right])
        {
            return false;
        }

       
        return IsPalindrome(s, left + 1, right - 1);
    }
}