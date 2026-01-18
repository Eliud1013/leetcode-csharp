using LeetCode.CSharp.BinarySearch.SearchInRotatedSortedArray;
using FluentAssertions;

namespace LeetCode.CSharp.Tests.BinarySearch
{
    public class SearchInRotatedSortedArrayTests
    {
        [Theory]
        [MemberData(nameof(TestCases))]
        public void TestSolution(int[] nums, int target, int expected)
        {
            var solution = new Solution();

            var result = solution.Search(nums, target);

            result.Should().Be(expected);
        }

        public static IEnumerable<object[]> TestCases()
        {
            yield return new object[]
            {
                new int[] {4,5,6,7,0,1,2},
                0,
                4
            };

            yield return new object[]
            {
                new int[] {4,5,6,7,0,1,2},
                3,
                -1
            };
            yield return new object[]
            {
                new int[] {1},
                0,
                -1
            };
        }

    }
}