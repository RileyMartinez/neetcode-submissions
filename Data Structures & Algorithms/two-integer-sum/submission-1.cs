public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        var indicesMap = new Dictionary<int, int>();

        // Create map
        for (var i = 0; i < nums.Length; i++) {
            indicesMap[nums[i]] = i;
        }

        // Calc diff of target and see if diff exists in the indices map
        // The indice in the diff can't be the current index
        // If so, return indices
        for (var i = 0; i < nums.Length; i++) {
            var diff = target - nums[i];

            if (indicesMap.ContainsKey(diff) && indicesMap[diff] != i) {
                return new int[] { i, indicesMap[diff] };
            }
        }

        return [];
    }
}
