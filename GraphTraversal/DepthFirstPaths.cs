namespace GraphTraversal;

internal class DepthFirstPaths(Graph graph) {
    private readonly bool[] _visited = new bool[graph.Vertices];
    private readonly int[] _edgeTo = new int[graph.Vertices];

    private int _source;

    public void StartFrom(int source) {
        for (var i = 0; i < graph.Vertices; i++) {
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
        _visited[v] = true;
        foreach (var a in graph.Adjacents(v)) {
            if (_visited[a])
                continue;

            _edgeTo[a] = v;
            DepthFirstSearch(a);
        }
    }
}
