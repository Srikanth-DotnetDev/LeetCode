# LeetCode in C#

Algorithm solutions in C# on .NET 10, each checked against known examples.

| # | Problem | Difficulty | Approach | Time | Extra space |
|---|---|---|---|---|---|
| 16 | [3Sum Closest](LeetCode/ThreeSumClosestSolution.cs) | Medium | Sort, then two pointers | O(n²) | O(log n) |
| 23 | [Merge k Sorted Lists](LeetCode/MergeKListsSolution.cs) | Hard | Min-heap | O(N log k) | O(k) |
| 23 | [Merge k Sorted Lists](LeetCode/MergeKListsSolution.cs) | Hard | Merge in pairs | O(N log k) | O(k) |
| 31 | [Next Permutation](LeetCode/NextPermutation.cs) | Medium | Swap at the pivot, reverse the tail | O(n) | O(1) |
| 123 | [Best Time to Buy and Sell Stock III](LeetCode/MaxProfitSolution.cs) | Hard | Dynamic programming | O(n) | O(1) |
| 2444 | [Count Subarrays With Fixed Bounds](LeetCode/CountSubArraysSolution.cs) | Hard | One pass over last-seen positions | O(n) | O(1) |
| 2845 | [Count of Interesting Subarrays](LeetCode/SubArrays.cs) | Medium | Prefix counts by remainder | O(n) | O(min(n, modulo)) |
| 3208 | [Alternating Groups II](LeetCode/AlternatingGrouping.cs) | Medium | Running length around the circle | O(n + k) | O(1) |

## Run the checks

```bash
dotnet run --project LeetCode
```
