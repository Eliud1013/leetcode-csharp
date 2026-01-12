namespace LeetCode.CSharp.BinarySearch.FindRightInterval;

public class Solution
{
    /*
        436. Find Right Interval

        Approach:
            1. Convert the intervals array into an array of tuples containing
               the start value and the original index.

            2. Sort the tuples by the start value.

            3. Iterate through each interval in the original array.

            4. Perform a binary search on the tuples array to find the
               first start value greater than or equal to the current interval’s end.
            
        Time Complexity:
            * O(n log n) using Array.Sort
            * O(n^2) using insertion sort
        
        Link: https://leetcode.com/problems/find-right-interval/
    */

    public int[] FindRightInterval(int[][] intervals)
    {
        int[] rightIntervals = new int[intervals.Length];
        var starts = new (int start, int index)[intervals.Length];

        for (int i = 0; i < intervals.Length; i++)
        {
            starts[i] = new(intervals[i][0], i);
        }

        Array.Sort(starts, (a, b) => a.start.CompareTo(b.start));
        //SortIntervals(starts); // LC-optimized

        Array.Fill(rightIntervals, -1);

        for (int i = 0; i < intervals.Length; i++)
        {
            int end = intervals[i][1];

            int l = 0;
            int r = intervals.Length - 1;

            while (l <= r)
            {
                int mi = l + (r - l) / 2;
                int mStart = starts[mi].start;

                if (mStart >= end)
                {
                    rightIntervals[i] = starts[mi].index;
                    r = mi - 1;
                }
                else
                {
                    l = mi + 1;
                }
            }
        }

        return rightIntervals;
    }

    private void SortIntervals((int, int)[] intervals)
    {
        for (int i = 1; i < intervals.Length; i++)
        {
            var key = intervals[i];
            int j = i - 1;

            while (j >= 0 && intervals[j].Item1 > key.Item1)
            {
                intervals[j + 1] = intervals[j];
                j--;
            }

            intervals[j + 1] = key;
        }
    }
}
