using LeetCode.CSharp.Common;

namespace LeetCode.CSharp.LinkedList.LinkedListCycleDetection;

public class Solution
{
    /*
    141. Linked List Cycle

    Approach:
        1. Check if the head is null. If so, return false.

        2. Use two pointers:
            - slow moves one step at a time.
            - fast moves two steps at a time.

        3. Traverse the list while fast and fast.Next are not null.

        4. If at any point slow and fast meet,
           it means there is a cycle.

        5. If the loop ends without pointers meeting,
           there is no cycle.

        6. Return true if a cycle is detected, otherwise false.

    Time Complexity:
        * O(n)

    Link: https://leetcode.com/problems/linked-list-cycle/
    */

    public bool HasCycle(ListNode head)
    {
        if (head is null)
            return false;

        var slow = head;
        var fast = head.Next;

        while (fast != null && fast.Next != null)
        {
            if (fast == slow)
            {
                return true;
            }
            slow = slow?.Next;
            fast = fast.Next.Next;
        }

        return false;
    }

}
