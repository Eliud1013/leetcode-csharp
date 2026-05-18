namespace LeetCode.CSharp.Backtracking.Permutations;

/*
    46. Permutations

    Approach:
        1. Create 'track' bool array, to keep track 
           of visited nums.
        
        2. Start building permutations recursively with 'Backtrack'

        3. If current permutation length equals nums length,
           add a copy of it to the 'results' array.

        4. Iterate through nums:
            - Skip already visited nums.
            - Add current num to permutation.
            - Mark current num as visited.
            - Call `Backtrack` recursively
            - Remove last added num.
            - Mark num as not visited.

    Time Complexity:
        * O(n * n!)

    Link: https://leetcode.com/problems/permutations
*/

public class Solution
{
    public List<List<int>> Permute(int[] nums)
    {
        List<List<int>> res = new();
        var track = new bool[nums.Length];

        Backtrack(new(), nums, track, res);
        return res;
    }

    private void Backtrack(
        List<int> current,
        int[] nums,
        bool[] track,
        List<List<int>> res)
    {
        if(current.Count == nums.Length)
        {
            res.Add(new List<int>(current));
            return;
        }

        for (int i = 0; i < nums.Length; i++)
        {
            if (track[i] == true)
                continue;

            current.Add(nums[i]);
            track[i] = true;

            Backtrack(current, nums, track, res);

            current.RemoveAt(current.Count - 1);
            track[i] = false;
        }
    }
}


