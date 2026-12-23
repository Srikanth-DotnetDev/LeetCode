namespace LeetCode.Solutions;

/* 
3208. Alternating Groups II
Medium
Topics
premium lock icon
Companies
Hint
There is a circle of red and blue tiles. You are given an array of integers colors and an integer k. The color of tile i is represented by colors[i]:

colors[i] == 0 means that tile i is red.
colors[i] == 1 means that tile i is blue.
An alternating group is every k contiguous tiles in the circle with alternating colors (each tile in the group except the first and last one has a different color from its left and right tiles).

Return the number of alternating groups.    

Note that since colors represents a circle, the first and the last tiles are considered to be next to each other.
*/


public static class AlternatingGrouping
{
    public static int CountAlternatingGroups(int[] colors, int k)
    {
        int n = colors.Length;
        if (n < k) return 0;

        // Walk the circle once, tracking the length of the current alternating run.
        // Going k - 1 tiles past the end covers the groups that wrap around.
        int count = 0;
        int run = 1;
        for (int i = 1; i < n + k - 1; i++)
        {
            run = colors[i % n] != colors[(i - 1) % n] ? run + 1 : 1;
            if (run >= k)
            {
                count++;
            }
        }
        return count;
    }
}
