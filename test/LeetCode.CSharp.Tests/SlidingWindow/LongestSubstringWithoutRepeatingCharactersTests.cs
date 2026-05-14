using LeetCode.CSharp.SlidingWindow.LongestSubstringWithoutRepeatingCharacters;
using FluentAssertions;

namespace LeetCode.CSharp.Tests.SlidingWindow
{
    public class LongestSubstringWithoutRepeatingCharactersTests
    {
        [Theory]
        [MemberData(nameof(TestCases))]
        public void TestSolution(string s, int expected)
        {
            var solution = new Solution();

            var result = solution.LengthOfLongestSubstring(s);

            result.Should().Be(expected);
        }

        public static IEnumerable<object[]> TestCases()
        {
            yield return new object[]
            {
                "zxyzxyz", 3
            };

            yield return new object[]
            {
                "xxxx", 1
            };

            yield return new object[]
            {
                "abcabcbb", 3
            };

            yield return new object[]
            {
                "pwwkew", 3
            };
        }
    }
}