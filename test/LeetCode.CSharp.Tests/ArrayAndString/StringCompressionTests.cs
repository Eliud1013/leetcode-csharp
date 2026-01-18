using LeetCode.CSharp.ArrayAndString.StringCompression.StringCompression;
using FluentAssertions;

namespace LeetCode.CSharp.Tests.ArrayAndString
{

    public class StringCompressionTests
    {
        [Theory]
        [MemberData(nameof(TestCases))]
        public void TestSolution(char[] chars, int expected, char[] compressedArray)
        {
            var solution = new Solution();

            var result = solution.Compress(chars);

            result.Should().Be(expected);
            chars.Take(result).Should().Equal(compressedArray);

        }

        public static IEnumerable<object[]> TestCases()
        {
            yield return new object[]
            {
                new char[] {'a','a','b','b','c','c','c'},
                6,
                new char[] {'a','2','b','2','c','3'}
            };

            yield return new object[]
            {
                new char[] {'a'},
                1,
                new char[] {'a'}
            };

            yield return new object[]
            {
                new char[] { 'a','b','b','b','b','b','b','b','b','b','b','b','b' },
                4,
                new char[] { 'a','b','1','2' }
            };

        }
    }


}