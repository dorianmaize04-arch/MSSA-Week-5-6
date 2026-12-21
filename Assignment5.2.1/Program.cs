/* Given a string s consisting of words and spaces, return the length of the last word in the string. A word is a maximal substring consisting of non-space characters only.

Example 1:

Input: s = "Hello World"
Output: 5
Explanation: The last word is "World" with length 5.
Example 2:

Input: s = " fly me to the moon "
Output: 4
Explanation: The last word is "moon" with length 4. */

using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter a sentence: ");
        string s = Console.ReadLine() ?? "";

        int result = LengthOfLastWord(s);

        Console.WriteLine($"Length of the last word: {result}");
    }

    static int LengthOfLastWord(string s)
    {
        int length = 0;
        int i = s.Length - 1;

        // Skip trailing spaces
        while (i >= 0 && s[i] == ' ')
        {
            i--;
        }

        // Count characters in the last word
        while (i >= 0 && s[i] != ' ')
        {
            length++;
            i--;
        }

        return length;
    }
}