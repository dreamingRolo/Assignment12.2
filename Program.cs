/* (#203)Given the head of a linked list and an integer val, remove all the nodes
 * of the linked list that has Node.val == val, and return the new head.
Input: head = [1,2,6,3,4,5,6], val = 6

Output: [1,2,3,4,5]

Example 2:

Input: head = [], val = 1

Output: []

Example 3:

Input: head = [7,7,7,7], val = 7

Output: []
*/


public class ListNode
{
    public int val;
    public ListNode next;
    public ListNode(int value)
    {
        val = value;
        next = null;
    }
}

class Program
{
    static void Main()
    {
        // Example 1: [1,2,6,3,4,5,6], val = 6 → [1,2,3,4,5]
        ListNode head1 = CreateList(new int[] { 1, 2, 6, 3, 4, 5, 6 });
        head1 = RemoveElements(head1, 6);
        PrintList(head1);

        // Example 2: [], val = 1 → []
        ListNode head2 = CreateList(new int[] { });
        head2 = RemoveElements(head2, 1);
        PrintList(head2);

        // Example 3: [7,7,7,7], val = 7 → []
        ListNode head3 = CreateList(new int[] { 7, 7, 7, 7 });
        head3 = RemoveElements(head3, 7);
        PrintList(head3);
    }

    public static ListNode RemoveElements(ListNode head, int val)
    {
        ListNode dummy = new ListNode(0);
        dummy.next = head;
        ListNode current = dummy;

        while (current.next != null)
        {
            if (current.next.val == val)
                current.next = current.next.next;
            else
                current = current.next;
        }

        return dummy.next;
    }

    // Helper: Create linked list from array
    public static ListNode CreateList(int[] values)
    {
        if (values.Length == 0) return null;
        ListNode head = new ListNode(values[0]);
        ListNode current = head;
        for (int i = 1; i < values.Length; i++)
        {
            current.next = new ListNode(values[i]);
            current = current.next;
        }
        return head;
    }

    // Helper: Print list
    public static void PrintList(ListNode head)
    {
        ListNode current = head;
        while (current != null)
        {
            Console.Write(current.val + (current.next != null ? " -> " : ""));
            current = current.next;
        }
        Console.WriteLine();
    }
}
