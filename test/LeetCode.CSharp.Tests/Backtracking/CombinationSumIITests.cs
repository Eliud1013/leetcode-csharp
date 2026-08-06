using LeetCode.CSharp.Backtracking.CombinationSumII;
using FluentAssertions;

namespace LeetCode.CSharp.Tests.Backtracking;

public class CombinationSumIITests
{
    [Theory]
    [MemberData(nameof(TestCases))]
    public void TestSolution(int[] candidates, int target, IList<IList<int>> expected)
    {
        var solution = new Solution();
        
        var result = solution.CombinationSum2(candidates, target);
        
        result.Should().BeEquivalentTo(expected);
    }

    public static IEnumerable<object[]> TestCases()
    {
        yield return new object[]
        {
            new[] { 10, 1, 2, 7, 6, 1, 5 },
            8,
            new List<IList<int>>
            {
                new List<int> { 1, 1, 6 },
                new List<int> { 1, 2, 5 },
                new List<int> { 1, 7 },
                new List<int> { 2, 6 }
            }
        };

        yield return new object[]
        {
            new[] { 2, 5, 2, 1, 2 },
            5,
            new List<IList<int>>
            {
                new List<int> { 1, 2, 2 },
                new List<int> { 5 }
            }
        };

        yield return new object[]
        {
            new[] { 1 },
            1,
            new List<IList<int>>
            {
                new List<int> { 1 }
            }
        };

        yield return new object[]
        {
            new[] { 1, 2, 3 },
            7,
            new List<IList<int>>()
        };
    }
}