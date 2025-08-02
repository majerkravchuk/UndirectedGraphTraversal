namespace GraphTraversal;

internal class BreadthFirstPaths(Graph graph) : IPaths {
    private readonly bool[] _visited = new bool[graph.Size];
    private readonly int[] _edgeTo = new int[graph.Size];

    private int _source;

    public void StartFrom(int source) {
        for (var i = 0; i < graph.Size; i++) {
            _visited[i] = false;
            _edgeTo[i] = 0;
        }

        _source = source;
        BreadthFirstSearch(source);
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

    private void BreadthFirstSearch(int v) {
        var queue = new Queue<int>();
        _visited[v] = true;
        queue.Enqueue(v);

        while (queue.Count > 0) {
            var x = queue.Dequeue();
            foreach (var a in graph.Adjacents(x)) {
                if (!_visited[a]) {
                    _edgeTo[a] = x;
                    _visited[a] = true;
                    queue.Enqueue(a);
                }
            }
        }
    }
}
