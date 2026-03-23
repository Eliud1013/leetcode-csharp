using LeetCode.CSharp.BinaryTree.BinaryTreeLevelOrderTraversal;
using FluentAssertions;

namespace LeetCode.CSharp.Tests.BinaryTree
{
    public class BinaryTreeLevelOrderTraversalTests
    {
        [Theory]
        [MemberData(nameof(TestCases))]
        public void TestSolution(TreeNode root, IList<IList<int>> expected)
        {
            var solution = new Solution();

            var result = solution.LevelOrder(root);

            result.Should().BeEquivalentTo(expected, options => options.WithStrictOrdering());
        }

        public static IEnumerable<object[]> TestCases()
        {

            yield return new object[]
            {
                new TreeNode(3,
                    new TreeNode(9),
                    new TreeNode(20,
                        new TreeNode(15),
                        new TreeNode(7))
                ),
            new List<IList<int>>
            {
                new List<int> { 3 },
                new List<int> { 9, 20 },
                new List<int> { 15, 7 }
            }
            };

            yield return new object[]
            {
            null,
            new List<IList<int>>()
            };

            yield return new object[]
            {
                new TreeNode(1),
                new List<IList<int>>
                {
                    new List<int> { 1 }
                }
            };
        }
    }
}