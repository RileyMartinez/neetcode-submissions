/**
 * Definition for singly-linked list.
 * public class ListNode {
 *     public int val;
 *     public ListNode next;
 *     public ListNode(int val=0, ListNode next=null) {
 *         this.val = val;
 *         this.next = next;
 *     }
 * }
 */
 
public class Solution {
    public ListNode ReverseList(ListNode head) {
        var currentNode = head;
        var stack = new Stack<ListNode>();

        while (currentNode != null) {
            stack.Push(currentNode);
            currentNode = currentNode.next;
        }

        var stackCount = stack.Count;
        for (var i = 0; i < stackCount; i++) {
            currentNode = stack.Pop();
            
            if (i == 0) {
                head = currentNode;
            }
            
            currentNode.next = stack.Count == 0 ? null : stack.Peek();
        }

        return head;
    }
}
