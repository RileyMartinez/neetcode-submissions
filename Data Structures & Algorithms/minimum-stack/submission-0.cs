public class MinStack {
    private Stack<int> _stack;
    private Stack<int> _minStack;

    public MinStack() {
        _stack = new Stack<int>();
        _minStack = new Stack<int>();
    }
    
    public void Push(int val) {
        _stack.Push(val);
        var currentMinVal = _minStack.Count == 0 ? val : _minStack.Peek();
        var newMinVal = Math.Min(val, currentMinVal);
        _minStack.Push(newMinVal);
    }
    
    public void Pop() {
        _stack.Pop();
        _minStack.Pop();
    }
    
    public int Top() {
        return _stack.Peek();
    }
    
    public int GetMin() {
        return _minStack.Peek();
    }
}
