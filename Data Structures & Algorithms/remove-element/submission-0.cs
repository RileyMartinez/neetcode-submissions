public class Solution {
    public int RemoveElement(int[] nums, int val) {
        var k = 0;

        // Iterate through nums
        for (var i = 0; i < nums.Length; i++) {
            if (nums[i] != val) {
                nums[k] = nums[i];
                k++;
            } 
        }

        return k;
    }
}