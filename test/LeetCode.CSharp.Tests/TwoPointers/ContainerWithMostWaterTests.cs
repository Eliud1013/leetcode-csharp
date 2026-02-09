using LeetCode.CSharp.TwoPointers.ContainerWithMostWater;
using FluentAssertions;

namespace LeetCode.CSharp.Tests.TwoPointers
{
    public class ContainerWithMostWaterTests
    {
        [Theory]
        [MemberData(nameof(TestCases))]
        public void TestSolution(int[] height, int expected)
        {
            var solution = new Solution();

            var result = solution.MaxArea(height);

            result.Should().Be(expected);
        }

        public static IEnumerable<object[]> TestCases()
        {
            yield return new object[]
            {
                new[] { 1, 8, 6, 2, 5, 4, 8, 3, 7 },
                49
            };

            yield return new object[]
            {
                new[] { 1, 1 },
                1
            };

            yield return new object[]
            {
                new[] { 4, 3, 2, 1, 4 },
                16
            };

            yield return new object[]
            {
                new[] { 1, 2, 1 },
                2
            };

        }
    }
}