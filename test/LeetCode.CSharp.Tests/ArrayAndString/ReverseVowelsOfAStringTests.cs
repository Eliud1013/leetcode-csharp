using LeetCode.CSharp.ArrayAndString.ReverseVowelsOfAString;
using FluentAssertions;

namespace LeetCode.CSharp.Tests.ArrayAndString
{
    public class ReverseVowelsOfAStringTests
    {
        [Theory]
        [MemberData(nameof(TestCases))]
        public void TestSolution(string s, string expected)
        {
            var solution = new Solution();

            var result = solution.ReverseVowels(s);

            result.Should().Be(expected);
        }


        public static IEnumerable<object[]> TestCases()
        {
            yield return new object[]
            {
                "IceCreAm",
                "AceCreIm"
            };

            yield return new object[]
            {
                "leetcode",
                "leotcede"
            };

        }

    }
}