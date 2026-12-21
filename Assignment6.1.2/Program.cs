/* Given an integer array nums, move all 0's to the end of it while maintaining the relative order of the non-zero elements.

Note that you must do this in-place without making a copy of the array.


Example 1:

Input: nums = [0,1,0,3,12]
Output: [1,3,12,0,0]
Example 2:

Input: nums = [0]
Output: [0] */

using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter the array elements separated by spaces: ");
        string input = Console.ReadLine() ?? "";

        string[] values = input.Split(' ',
            StringSplitOptions.RemoveEmptyEntries);

        int[] nums = new int[values.Length];

        for (int i = 0; i < values.Length; i++)
        {
            nums[i] = Convert.ToInt32(values[i]);
        }

        MoveZeroes(nums);

        Console.WriteLine("Updated array: " + string.Join(", ", nums));
    }

    static void MoveZeroes(int[] nums)
    {
        int position = 0;

        
        for (int i = 0; i < nums.Length; i++)
        {
            if (nums[i] != 0)
            {
                nums[position] = nums[i];
                position++;
            }
        }

        
        for (int i = position; i < nums.Length; i++)
        {
            nums[i] = 0;
        }
    }
}