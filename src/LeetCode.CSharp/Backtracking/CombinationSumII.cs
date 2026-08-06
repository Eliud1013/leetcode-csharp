namespace LeetCode.CSharp.Backtracking.CombinationSumII;

/*
    40. Combination Sum II

    Approach:
        1. Create global variable 'ans' to store all possible combinations.
        2. Sort the candidates array for easily removing  duplicates.
        3. Start backtracking with 'Backtrack' method.

    Time Complexity:
        * 

    Link: https://leetcode.com/problems/combination-sum-ii
*/

public class Solution {
    public List<List<int>> ans = new();

    public List<List<int>> CombinationSum2(int[] candidates, int target) {
        var current = new List<int>();
        Array.Sort(candidates);

        Backtrack(candidates, target, 0, current);

        return ans;
    }

    private void Backtrack(int[] candidates, int target, int index, List<int> current, int actualSum = 0) {
        if(actualSum == target) {
            ans.Add(new List<int>(current));
            return;
        }

        if (actualSum > target)
            return;

        if(index == candidates.Length)
            return;

        current.Add(candidates[index]);
        
        int newSum = actualSum + candidates[index];
        int next = index +1;

        while(next < candidates.Length -1
              && candidates[index] == candidates[next]) {
            next++;
        }
        
        Backtrack(candidates, target, index + 1, current, newSum);
        current.RemoveAt(current.Count() -1);
        Backtrack(candidates, target, next, current, actualSum);
    }
}
