public class Solution {
    public int[] GetConcatenation(int[] nums) {
        var pos = 0;
        var ans = new int[2 * nums.Length];

        for (var i = 0; i < 2; i++) {
            foreach (var num in nums) {
                ans[pos] = num;
                pos++;
            }
        }

        return ans;
    }
}