namespace LeetCode.CSharp.SlidingWindow.LongestSubstringWithoutRepeatingCharacters;

public class Solution
{
    /*
    3. Longest Substring Without Repeating Characters

    Approach:
        1. Iterate through each char in the string using
           a right pointer (r).

        2. Store visited characters inside a HashSet.

        3. If the current char already exists in 'seen',
           use the sliding window technique:
           
           - Remove characters starting from the left
             pointer (l)
           - Move l forward until the duplicate
             character no longer exists in the HashSet

        4. Add the current character to the HashSet.

        5. Calculate the current window length and update
            the maximum substring length.

      
    Time Complexity:
        * O(n)

    Link: https://leetcode.com/problems/longest-substring-without-repeating-characters
*/
    public int LengthOfLongestSubstring(string s)
    {
        var seen = new HashSet<char>();
        int max = int.MinValue;
        int l = 0;

        for (int r = 0; r < s.Length; r++)
        {
            var current = s[r];

            while (seen.Contains(current))
            {
                seen.Remove(s[l]);
                l++;
            }
            seen.Add(current);
            max = Math.Max(max, r - l + 1);
        }

        return max == int.MinValue
            ? 0
            : max;
    }
}
