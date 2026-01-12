using LeetCode.CSharp.BinarySearch.FindFirstAndLastPositionOfElementInSortedArray;
using FluentAssertions;

namespace LeetCode.CSharp.Tests.BinarySearch
{
    public class FindFirstAndLastPositionOfElementInSortedArrayTests
    {
        [Theory]
        [MemberData(nameof(TestCases))]
        public void TestSolution(int[] nums, int target, int[] expected)
        {
            var solution = new Solution();

            int[] result = solution.SearchRange(nums, target);

            result.Should().BeEquivalentTo(expected);
        }

        public static IEnumerable<object[]> TestCases()
        {
            yield return new object[]
            {
                new int[] {5,7,7,8,8,10},
                8,
                new int[] {3,4},
            };

            yield return new object[]
            {
                new int[] {5,7,7,8,8,10},
                6,
                new int[] {-1,-1},
            };

            yield return new object[]
            {
                new int[] {},
                0,
                new int[] {-1,-1},
            };
        }
    }
}