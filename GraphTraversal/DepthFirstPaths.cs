namespace GraphTraversal;

internal class DepthFirstPaths(Graph graph) : IPaths {
    private readonly bool[] _visited = new bool[graph.Size];
    private readonly int[] _edgeTo = new int[graph.Size];

    private int _source;

    public void StartFrom(int source) {
        for (var i = 0; i < graph.Size; i++) {
            _visited[i] = false;
            _edgeTo[i] = 0;
        }

        _source = source;
        DepthFirstSearch(source);
    }

    public bool HasPathTo(int target) {
        return _visited[target];
    }

    public IEnumerable<int>? PathTo(int target) {
        if (!_visited[target])
            return null;

        var path = new Stack<int>();
        for (var v = target; v != _source; v = _edgeTo[v])
            path.Push(v);
        path.Push(_source);

        return path;
    }

    private void DepthFirstSearch(int v) {
        var stack = new Stack<int>();
        _visited[v] = true;
        stack.Push(v);

        while (stack.Count > 0) {
            var x = stack.Pop();
            foreach (var a in graph.Adjacents(x)) {
                if (!_visited[a]) {
                    _edgeTo[a] = x;
                    _visited[a] = true;
                    stack.Push(a);
                }
            }
        }
    }
}
