public class Solution {
    public int CalPoints(string[] operations) {
        // [1, 2, +, C, 5, D]
        var stack = new Stack<int>();

        foreach (var op in operations) {
            if (op == "+") {
                var top = stack.Pop();
                var newTop = top + stack.Peek();
                stack.Push(top);
                stack.Push(newTop);
            } else if (op == "D") {
                stack.Push(2 * stack.Peek());
            } else if (op == "C") {
                stack.Pop();
            } else {
                stack.Push(int.Parse(op));
            }
        }

        var total = 0;
        foreach (var score in stack) {
            total += score;
        }

        return total;
    }
}