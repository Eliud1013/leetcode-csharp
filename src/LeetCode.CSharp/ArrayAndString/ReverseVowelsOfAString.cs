namespace LeetCode.CSharp.ArrayAndString.ReverseVowelsOfAString;

public class Solution
{
    /*
        345. Reverse Vowels of a String

        Approach:
            1. Store all vowels (both lowercase and uppercase) in a HashSet
            
            2. Convert the string into a char array.
            
            3. Set two pointers at the beginning and end of the string.
            
            4. Move the pointers toward the center:
            - If left is not pointing to a vowel, move it forward.
            - If right is not pointing to a vowel, move it backward.
            - If both pointers point to vowels, swap them and move both pointers.
            


        Time Complexity:
            * O(n)
        
        Link: https://leetcode.com/problems/reverse-vowels-of-a-string/
    */

    public string ReverseVowels(string s)
    {
        var vowels = new HashSet<char> { 'a', 'e', 'i', 'o', 'u', 'A', 'E', 'I', 'O', 'U' };
        var chars = s.ToCharArray();
        int l = 0;
        int r = s.Length - 1;

        while (l < r)
        {
            bool isLeftVowel = vowels.Contains(chars[l]);
            bool isRightVowel = vowels.Contains(chars[r]);

            if (!isLeftVowel) l++;

            if (!isRightVowel) r--;

            if (isLeftVowel && isRightVowel)
            {
                (chars[l], chars[r]) = (chars[r], chars[l]);
                l++;
                r--;
            }
        }

        return new String(chars);
    }

}
