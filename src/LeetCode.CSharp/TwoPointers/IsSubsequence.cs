namespace LeetCode.CSharp.TwoPointers.IsSubsequence;

public class Solution
{
    /*
        392. Is Subsequence

        Approach:
            1. Initialize a pointer at the start of string `s`.

            2. Iterate through string `t`, and every time a character in `t`
               matches the current character in `s`, move the pointer forward.
            3. If the pointer reaches the end of `s`, all characters were found
               in order, meaning `s` is a subsequence of `t`.
               If `s` is empty, it is always a subsequence.
           
        Time Complexity:
            * O(n)
        
        Link: https://leetcode.com/problems/is-subsequence/
    */

    public bool IsSubsequence(string s, string t)
    {
        if (String.IsNullOrEmpty(s))
            return true;

        var letters = s.ToCharArray();
        int index = 0;

        foreach (char c in t)
        {
            if (index < letters.Length && c == letters[index])
                index++;
        }

        return index == letters.Length;
    }
}
