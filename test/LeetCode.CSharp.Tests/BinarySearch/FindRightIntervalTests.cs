using LeetCode.CSharp.BinarySearch.FindRightInterval;
using FluentAssertions;

namespace LeetCode.CSharp.Tests.BinarySearch
{
    public class FindRightIntervalTests
    {
        [Theory]
        [MemberData(nameof(TestCases))]
        public void TestSolution(int[][] intervals, int[] expected)
        {
            var solution = new Solution();

            var result = solution.FindRightInterval(intervals);

            result.Should().BeEquivalentTo(expected);
        }

        public static IEnumerable<object[]> TestCases()
        {
            yield return new object[]
            {
                new int[][] { new int[] {1,2}},
                new int[] {-1}

            };

            yield return new object[]
            {
                new int[][]
                {
                    new int[] {3,4},
                    new int[] {2,3},
                    new int[] {1,2}
                },
                new int[] {-1,0,1}
            };

            yield return new object[]
            {
                new int[][]
                {
                    new int[] {1,4},
                    new int[] {2,3},
                    new int[] {3,4}
                },
                new int[] {-1,2,-1}
            };
        }
    }
}