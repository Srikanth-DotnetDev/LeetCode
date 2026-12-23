using LeetCode.Solutions;

// Runs every solution against known examples. Exits with an error code if any fail.
int failures = 0;

Check("16   3Sum Closest", ThreeSumClosestSolution.ThreeSumClosest([-1, 2, 1, -4], 1), 2);
Check("23   Merge k Lists (heap)", Text(MergeKListsSolution.MergeKLists(Lists())), "1,1,2,3,4,4,5,6");
Check("23   Merge k Lists (pairs)", Text(MergeKListsSolution.MergeKListsByPairs(Lists())), "1,1,2,3,4,4,5,6");
Check("31   Next Permutation", string.Join(",", NextPermutation.NextPermutationSolution([1, 1, 5])), "1,5,1");
Check("123  Stock III", MaxProfitSolution.MaxProfit([3, 3, 5, 0, 0, 3, 1, 4]), 6);
Check("123  Stock III", MaxProfitSolution.MaxProfit([1, 2, 3, 4, 5]), 4);
Check("2444 Fixed Bounds", CountSubArraysSolution.CountSubarrays([1, 3, 5, 2, 7, 5], 1, 5), 2L);
Check("2845 Interesting Subarrays", SubArrays.CountInterestingSubarrays([3, 1, 9, 6], 3, 0), 2L);
Check("2845 Interesting Subarrays", SubArrays.CountInterestingSubarrays([3, 2, 4], 2, 1), 3L);
Check("3208 Alternating Groups II", AlternatingGrouping.CountAlternatingGroups([0, 1, 0, 1, 0], 3), 3);
Check("3208 Alternating Groups II", AlternatingGrouping.CountAlternatingGroups([1, 1, 0, 1], 4), 0);

return failures == 0 ? 0 : 1;

void Check<T>(string name, T actual, T expected)
{
    bool passed = EqualityComparer<T>.Default.Equals(actual, expected);
    if (!passed) failures++;
    Console.WriteLine($"{(passed ? "PASS" : "FAIL")}  {name}: {actual}{(passed ? "" : $" (expected {expected})")}");
}

static ListNode?[] Lists() =>
[
    new(1, new(4, new(5))),
    new(1, new(3, new(4))),
    new(2, new(6))
];

static string Text(ListNode? node)
{
    List<int> values = [];
    for (; node != null; node = node.Next) values.Add(node.Val);
    return string.Join(",", values);
}
