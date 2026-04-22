namespace Application.LeetCode_Examples;
public static class ThreeSumClosestSolution
{
    public static int ThreeSumClosest(int[] nums, int target)
    {
        Array.Sort(nums);
        int closestSum = int.MaxValue;
        int minDiff = int.MaxValue;

        for (int i = 0; i < nums.Length - 2; i++)
        {
            int left = i + 1;
            int right = nums.Length - 1;

            while (left < right)
            {
                int currentSum = nums[i] + nums[left] + nums[right];
                int currentDiff = Math.Abs(currentSum - target);

                if (currentDiff < minDiff)
                {
                    minDiff = currentDiff;
                    closestSum = currentSum;
                }

                if (currentSum < target)
                {
                    left++;
                }
                else if (currentSum > target)
                {
                    right--;
                }
                else
                {
                    return currentSum; // Exact match found
                }
            }
        }

        return closestSum;
    }
}
