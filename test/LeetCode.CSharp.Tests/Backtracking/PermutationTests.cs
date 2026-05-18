using LeetCode.CSharp.Backtracking.Permutations;
using FluentAssertions;

namespace LeetCode.CSharp.Tests.Backtracking
{
    public class PermutationTests
    {
        [Theory]
        [MemberData(nameof(TestCases))]
        public void TestSolution(int[] nums, List<List<int>> expected)
        {
            var solution = new Solution();

            var result = solution.Permute(nums);

            result.Should().BeEquivalentTo(expected);
        }

        public static IEnumerable<object[]> TestCases()
        {
            yield return new object[]
            {
                new[] { 1, 2, 3 },
                new List<List<int>>
                {
                    new() { 1, 2, 3 },
                    new() { 1, 3, 2 },
                    new() { 2, 1, 3 },
                    new() { 2, 3, 1 },
                    new() { 3, 1, 2 },
                    new() { 3, 2, 1 }
                }
            };

            yield return new object[]
            {
                new[] { 0, 1 },
                new List<List<int>>
                {
                    new() { 0, 1 },
                    new() { 1, 0 }
                }
            };

            yield return new object[]
            {
                new[] { 1 },
                new List<List<int>>
                {
                    new() { 1 }
                }
            };

            yield return new object[]
            {
                Array.Empty<int>(),
                new List<List<int>>
                {
                    new()
                }
            };
        }
    }
}