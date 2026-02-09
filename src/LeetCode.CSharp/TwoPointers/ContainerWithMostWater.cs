namespace LeetCode.CSharp.TwoPointers.ContainerWithMostWater;

public class Solution
{
    /*
        11. Container With Most Water

        Approach:
            1. Place one pointer at the start and one at the end of the array.
            
            2. Calculate the area using the shorter height and the distance
               between the two pointers.
            
            3. Save the maximum area found.
            
            4. Move the pointer with the smaller height inward.
            
            5. Repeat until the pointers meet.
           
        Time Complexity:
            * O(n)
        
        Link: https://leetcode.com/problems/container-with-most-water/
    */
    public int MaxArea(int[] height)
    {
        int max = int.MinValue;
        int left = 0;
        int right = height.Length - 1;

        while (left < right)
        {
            int leftVal = height[left];
            int rightVal = height[right];

            int h = Math.Min(leftVal, rightVal);
            int w = right - left;

            int v = h * w;
            max = Math.Max(max, v);

            if (leftVal > rightVal)
            {
                right--;
            }
            else
            {
                left++;
            }
        }

        return max;
    }
}
