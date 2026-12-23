public class Solution {
    public int FindMaxConsecutiveOnes(int[] nums) {
        var runningCount = 0;
        var maxCount = 0;

        for (var i = 0; i < nums.Length; i++) {
            if (nums[i] == 0) {
                runningCount = 0;
            } 
            else {
                runningCount++;
            }

            if (runningCount > maxCount) {
                maxCount = runningCount;
            }
        }

        return maxCount;
    }
}