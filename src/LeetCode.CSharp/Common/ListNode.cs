namespace LeetCode.CSharp.Common
{
    public class ListNode
    {
        public int Value;
        public ListNode? Next = null;

        public ListNode(int value = 0, ListNode? next = null)
        {
            Value = value;
            Next = next;
        }
    }
}