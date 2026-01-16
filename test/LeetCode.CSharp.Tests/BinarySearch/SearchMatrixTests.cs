using LeetCode.CSharp.BinarySearch.SearchA2DMatrix;
using FluentAssertions;

namespace LeetCode.CSharp.Tests.BinarySearch
{
    public class SearchMatrixTests
    {
        [Theory]
        [MemberData(nameof(TestCases))]
        public void TestSolution(int[][] matrix, int target, bool expected)
        {
            var solution = new Solution();

            var result = solution.SearchMatrix(matrix, target);

            result.Should().Be(expected);
        }


        public static IEnumerable<object[]> TestCases()
        {
            yield return new object[]
            {
                new int[][] {  new int[] {1,3,5,7}, new int[] {10,11,16,20}, new int[] {23,30,34,60} },
                3,
                true
            };

            yield return new object[]
            {
                new int[][] {
                    new[] {1,3,5,7},
                    new[] {10,11,16,20},
                    new[] {23,30,34,60}
                },
                13,
                false
            };

            yield return new object[]
            {
                new int[][] { new[] {1,2,3,4} },
                3,
                true
            };
        }
    }
}