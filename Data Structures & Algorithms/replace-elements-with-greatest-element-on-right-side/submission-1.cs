public class Solution {
    public int[] ReplaceElements(int[] arr) {
        var answer = new int[arr.Length];

        for (var i = 0; i < arr.Length; i++) {
            var max = -1;
            for (var j = i + 1; j < arr.Length; j++) {
                if (arr[j] > max) {
                    max = arr[j];
                }
            }
            answer[i] = max;
        }

        return answer;
    }
}