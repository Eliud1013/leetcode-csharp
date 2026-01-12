namespace LeetCode.CSharp.BinarySearch.FindFirstAndLastPositionOfElementInSortedArray;

public class Solution
{
    /*
        34. Find First and Last Position of Element in Sorted Array

        Approach:
            1. Use binary search to find the first occurrence of the target.
            
            2. Use binary search again to find the last occurrence of the target.
            
            3. When the target is found, continue searching to the left or right
               to locate the boundary positions.

        Time Complexity:
            * O(log n) for SearchRange
            * O(n) for SearchRangeLinear

        Link: https://leetcode.com/problems/find-first-and-last-position-of-element-in-sorted-array/
    */
    public int[] SearchRange(int[] nums, int target)
    {
        int first = BinarySearch(nums, target, false);
        int last = BinarySearch(nums, target, true);

        return new int[] { first, last };
    }

    public int[] SearchRangeLinear(int[] nums, int target)
    {
        int first = -1;
        int last = -1;

        for (int i = 0; i < nums.Length; i++)
        {
            if (nums[i] == target)
            {
                if (first == -1)
                {
                    first = i;
                }
                last = i;
            }
        }

        return new int[] { first, last };
    }

    private int BinarySearch(int[] nums, int target, bool searchRight)
    {
        int l = 0;
        int r = nums.Length - 1;
        int result = -1;

        while (l <= r)
        {
            int m = l + (r - l) / 2;

            if (nums[m] > target)
            {
                r = m - 1;
            }
            else if (nums[m] < target)
            {
                l = m + 1;
            }
            else if (nums[m] == target)
            {
                result = m;
                if (searchRight)
                {
                    l = m + 1;
                }
                else
                {
                    r = m - 1;
                }
            }
        }
        return result;
    }

}