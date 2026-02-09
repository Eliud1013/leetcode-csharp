using LeetCode.CSharp.TwoPointers.IsSubsequence;
using FluentAssertions;

namespace LeetCode.CSharp.Tests.TwoPointers
{
    public class IsSubsequenceTests
    {
        [Theory]
        [MemberData(nameof(TestsCases))]
        public void TestSolution(string s, string t, bool expected)
        {
            var solution = new Solution();

            var result = solution.IsSubsequence(s, t);

            result.Should().Be(expected);
        }

        public static IEnumerable<object[]> TestsCases()
        {
            yield return new object[] { "abc", "ahbgdc", true };
            yield return new object[] { "axc", "ahbgdc", false };
            yield return new object[] { "", "ahbgdc", true };
            yield return new object[] { "", "", true };
        }

    }
}