namespace Application.LeetCode_Examples
{
    public class ListNode(int val = 0, ListNode? next = null)
    {
        public int Val { get; set; } = val;
        public ListNode? Next { get; set; } = next;
    }
    public static class MergeKListsSolution
    {
        public static ListNode? MergeKLists(IList<ListNode?> lists)
        {
            if (lists == null || lists.Count == 0)
                return null;

            ListNode dummy = new(0);
            ListNode current = dummy;
            PriorityQueue<ListNode, int> minHeap = new();

            foreach (ListNode? list in lists)
            {
                if (list != null)
                    minHeap.Enqueue(list, list.Val);
            }

            while (minHeap.Count > 0)
            {
                ListNode node = minHeap.Dequeue();
                current.Next = node;
                current = current.Next;

                if (node.Next != null)
                    minHeap.Enqueue(node.Next, node.Next.Val);
            }

            return dummy.Next;
        }
        // write one more method with same functionality but better performance 
        public static ListNode? MergeKListsOptimized(IList<ListNode?> lists)
        {
            if (lists == null || lists.Count == 0)
                return null;

            ListNode dummy = new(0);
            ListNode current = dummy;
            SortedSet<(int val, ListNode node)> minHeap = [];

            foreach (ListNode? list in lists)
            {
                if (list != null)
                    minHeap.Add((list.Val, list));
            }

            while (minHeap.Count > 0)
            {
                (int val, ListNode node) = minHeap.Min;
                minHeap.Remove(minHeap.Min);
                current.Next = node;
                current = current.Next;

                if (node.Next != null)
                    minHeap.Add((node.Next.Val, node.Next));
            }

            return dummy.Next;
        }
    }
}
