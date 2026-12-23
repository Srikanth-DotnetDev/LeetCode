namespace LeetCode.Solutions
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

        /// <summary>Merges lists in pairs. Same O(N log k) time as the heap, without a heap; extra space is one O(k) array.</summary>
        public static ListNode? MergeKListsByPairs(IList<ListNode?> lists)
        {
            if (lists == null || lists.Count == 0)
                return null;

            ListNode?[] work = [.. lists];
            for (int step = 1; step < work.Length; step *= 2)
            {
                for (int i = 0; i + step < work.Length; i += step * 2)
                {
                    work[i] = MergeTwo(work[i], work[i + step]);
                }
            }

            return work[0];
        }

        private static ListNode? MergeTwo(ListNode? a, ListNode? b)
        {
            ListNode dummy = new();
            ListNode tail = dummy;
            while (a != null && b != null)
            {
                if (a.Val <= b.Val)
                {
                    tail.Next = a;
                    a = a.Next;
                }
                else
                {
                    tail.Next = b;
                    b = b.Next;
                }
                tail = tail.Next;
            }

            tail.Next = a ?? b;
            return dummy.Next;
        }
    }
}
