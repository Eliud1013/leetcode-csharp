namespace LeetCode.CSharp.BinaryTree.BinaryTreeLevelOrderTraversal;

public class Solution
{
    /*
    102. Binary Tree Level Order Traversal
    
    Approach:
        1. Check if the root is null. If so, return an empty list.
    
        2. Initialize a queue and enqueue the root node.
    
        3. While the queue is not empty:
            - Get the current level size (number of nodes in the queue).
            - Create a list to store values for the current level.
    
        4. Process all nodes in the current level:
            - Dequeue each node.
            - Add its value to the current level list.
            - Enqueue its left and right children if they exist.
    
        5. Add the current level list to the result.
    
        6. Repeat until all levels are processed.
    
        7. Return the final result.
    
    Time Complexity:
        * O(n)
    
    
    Link: https://leetcode.com/problems/binary-tree-level-order-traversal/
    */
    public IList<IList<int>> LevelOrder(TreeNode root)
    {
        IList<IList<int>> result = new List<IList<int>>();

        if (root is null)
            return result;

        var nodes = new Queue<TreeNode>();

        nodes.Enqueue(root);

        while (nodes.Count > 0)
        {
            int levelSize = nodes.Count;
            List<int> currentLevel = new();

            for (int i = 0; i < levelSize; i++)
            {
                var node = nodes.Dequeue();

                currentLevel.Add(node.Value);

                if (node.Left != null) nodes.Enqueue(node.Left);
                if (node.Right != null) nodes.Enqueue(node.Right);
            }
            result.Add(currentLevel);
        }
        return result;
    }
}
