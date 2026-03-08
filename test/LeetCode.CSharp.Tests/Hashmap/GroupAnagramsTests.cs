using LeetCode.CSharp.Hashmap.GroupAnagrams;
using FluentAssertions;

namespace LeetCode.CSharp.Tests.Hashmap
{
    public class GroupAnagramsTests
    {
        [Theory]
        [MemberData(nameof(TestCases))]
        public void TestSolution(string[] strs, IList<IList<string>> expected)
        {
            var solution = new Solution();

            var result = solution.GroupAnagrams(strs);

            result.Should().BeEquivalentTo(expected);
        }

        public static IEnumerable<object[]> TestCases()
        {
            yield return new object[]
            {
                new string[] { "eat","tea","tan","ate","nat","bat" },
                new List<IList<string>>
                {
                    new List<string>{ "eat","tea","ate" },
                    new List<string>{ "tan","nat" },
                    new List<string>{ "bat" }
                }
            };

            yield return new object[]
            {
                new string[] { "a" },
                new List<IList<string>>
                {
                    new List<string>{ "a" }
                }
            };

            yield return new object[]
            {
                new string[] { "" , "" },
                new List<IList<string>>
                {
                    new List<string>{ "", "" }
                }
            };
        }
    }
}