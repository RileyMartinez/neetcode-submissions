public class Solution {
    public bool IsValid(string s) {
        // s = '(){}[]'
        var stack = new Stack<char>();
        var brackets = new Dictionary<char, char> 
        {
            { ')', '(' },
            { '}', '{' },
            { ']', '[' }
        };

        for (var i = 0; i < s.Length; i++) {
            if (isClosingBracket(s[i])) {
                if (stack.Count == 0 || brackets[s[i]] != stack.Pop()) {
                    return false;
                }
            } else {
                stack.Push(s[i]);
            }
        }

        return stack.Count == 0;
    }

    private bool isClosingBracket(char bracket) {
        return bracket == ')' || bracket == '}' || bracket == ']';
    }
}
