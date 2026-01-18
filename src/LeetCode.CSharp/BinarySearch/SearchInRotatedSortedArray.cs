namespace LeetCode.CSharp.BinarySearch.SearchInRotatedSortedArray;

public class Solution
{
    /*
        33. Search in Rotated Sorted Array

        Approach:
            1. Use binary search with two pointers (left and right) on the rotated sorted array.
               On each iteration, compute the middle index and return it if nums[mid] equals the target.
            
            2. Compare nums[left] and nums[mid] to determine if the left side is sorted.
               If it is, check whether the target is within this sorted range. 
               If so, update right and search only in that side of the array.
               Otherwise, update left and search only in the other side.

            3. If the left side is not sorted, then the right side must be sorted.
               Check whether the target lies within that range.
               If so, update left and search only in that side of the array.
               Otherwise, update right and search only in the other side.


        Time Complexity:
            * O(log(n))
        
        Link: https://leetcode.com/problems/search-in-rotated-sorted-array/
    */
    public int Search(int[] nums, int target)
    {
        int l = 0;
        int r = nums.Length - 1;

        while (l <= r)
        {
            int m = l + (r - l) / 2;

            if (nums[m] == target)
            {
                return m;
            }

            if (nums[l] <= nums[m])
            {
                if (target >= nums[l] && target < nums[m])
                {
                    r = m - 1;
                }
                else
                {
                    l = m + 1;
                }
                continue;
            }

            if (target <= nums[r] && target > nums[m])
            {
                l = m + 1;
            }
            else
            {
                r = m - 1;
            }
        }
        return -1;
    }
}