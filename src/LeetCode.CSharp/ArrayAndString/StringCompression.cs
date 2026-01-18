namespace LeetCode.CSharp.ArrayAndString.StringCompression.StringCompression;

public class Solution
{
    /*
        443. String Compression

        Approach:
        1. Use two pointers to compress the array in place.
        
        2. One pointer iterates through the array to count consecutive equal characters.
        
        3. The second pointer tracks the position where the compressed result is written.
        
        4. For each group of characters, write the character and, if the count is greater than one,
           write each digit of the count.
           
        5. Return the final write position as the new length of the array.

        Time Complexity:
            * O(n)
        
        Link: https://leetcode.com/problems/string-compression
    */
    public int Compress(char[] chars)
    {
        char current = chars[0];
        int index = 0;
        int gl = 1;

        for (int i = 1; i < chars.Length; i++)
        {
            if (current == chars[i])
            {
                gl++;
            }
            else
            {
                chars[index++] = current;

                if (gl > 1)
                {
                    foreach (char c in gl.ToString())
                    {
                        chars[index++] = c;
                    }
                    gl = 1;
                }
                current = chars[i];
            }
        }

        chars[index++] = current;
        if (gl > 1)
        {
            foreach (char c in gl.ToString())
            {
                chars[index++] = c;
            }
        }

        return index;
    }
}
