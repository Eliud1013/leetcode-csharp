namespace LeetCode.CSharp.BinarySearch.SearchA2DMatrix;

public class Solution
{
    /*
        74. Search a 2D Matrix

        Approach:
            1. Perform a binary search on the rows. Use the first and last 
            element of each row to identify the row where the target could exist

            2. Once the candidate row is found, perform a standard binary search on that row.

        Time Complexity:
            * O(log(m) + log(n))
        
        Link: https://leetcode.com/problems/search-a-2d-matrix/
    */
    public bool SearchMatrix(int[][] matrix, int target)
    {
        int l = 0;
        int r = matrix.Length - 1;

        while (l <= r)
        {
            int m = l + (r - l) / 2;

            int[] currentRow = matrix[m];
            int lastCol = currentRow[currentRow.Length - 1];
            int firstCol = currentRow[0];

            if (lastCol < target)
            {
                l = m + 1;
            }
            else if (firstCol > target)
            {
                r = m - 1;
            }
            else
            {
                return BinarySearch(currentRow, target);
            }
        }

        return false;
    }

    private bool BinarySearch(int[] nums, int target)
    {
        int l = 0;
        int r = nums.Length - 1;

        while (l <= r)
        {
            int m = l + (r - l) / 2;

            if (nums[m] == target)
            {
                return true;
            }
            else if (nums[m] > target)
            {
                r = m - 1;
            }
            else if (nums[m] < target)
            {
                l = m + 1;
            }
        }

        return false;
    }
}
