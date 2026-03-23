
using LeetCode.CSharp.LinkedList.LinkedListCycleDetection;
using FluentAssertions;
using LeetCode.CSharp.Common;

namespace LeetCode.CSharp.Tests.LinkedList
{
    public class LinkedListCycleDetectionTests
    {
        [Theory]
        [MemberData(nameof(TestCases))]
        public void TestSolution(ListNode head, bool expected)
        {
            var solution = new Solution();

            var result = solution.HasCycle(head);

            result.Should().Be(expected);
        }

        public static IEnumerable<object[]> TestCases()
        {
            var node1 = new ListNode(3);
            var node2 = new ListNode(2);
            var node3 = new ListNode(0);
            var node4 = new ListNode(-4);

            node1.Next = node2;
            node2.Next = node3;
            node3.Next = node4;
            node4.Next = node2;

            yield return new object[]
            {
                node1,
                true
            };


            var a = new ListNode(1);
            var b = new ListNode(2);

            a.Next = b;
            b.Next = null;

            yield return new object[]
            {
                a,
                false
            };

            var single = new ListNode(1);

            yield return new object[]
            {
                single,
                false
            };
        }

    }
}