public class Solution {
    public int[] GetConcatenation(int[] nums) {
        var pos = 0;
        var ans = new int[2 * nums.Length];

        for (var i = 0; i < nums.Length; i++) {
            ans[i] = nums[i];
            pos++;
        }

        for (var j = 0; j < nums.Length; j++) {
            ans[pos] = nums[j];
            pos++;
        }

        return ans;
    }
}