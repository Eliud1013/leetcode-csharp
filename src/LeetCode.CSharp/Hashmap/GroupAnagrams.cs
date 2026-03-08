namespace LeetCode.CSharp.Hashmap.GroupAnagrams;

public class Solution
{
    /*
    49. Group Anagrams

    Approach:
        1. Iterate through each word in the array.

        2. Sort the characters of the word to create
           a normalized key. All anagrams produce
           the same sorted string.

        3. Use a Dictionary where the key is the
           sorted word and the value is the list
           of words that match that key.

        4. Add each word to its corresponding group.

        5. Return all the grouped anagrams.
      
    Time Complexity:
        * O(n * k log k)

    Link: https://leetcode.com/problems/group-anagrams/
*/
    public IList<IList<string>> GroupAnagrams(string[] strs)
    {
        Dictionary<string, List<string>> dict = new();

        foreach (string word in strs)
        {
            char[] arr = word.ToCharArray();
            Array.Sort(arr);

            string key = new String(arr);

            if (dict.ContainsKey(key))
            {
                dict[key].Add(word);
            }
            else
            {
                dict[key] = new List<string>() { word };
            }
        }

        return dict.Values.ToList<IList<string>>();
    }
}
