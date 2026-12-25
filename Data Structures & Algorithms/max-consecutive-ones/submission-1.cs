public class Solution {
    public int FindMaxConsecutiveOnes(int[] nums) {
        var currentCount = 0;
        var maxCount = 0;

        foreach (var num in nums) {
            if (num == 0) {
                maxCount = Math.Max(maxCount, currentCount);
                currentCount = 0;
            } else {
                currentCount++;
            }
        }

        return Math.Max(maxCount, currentCount);
    }
}