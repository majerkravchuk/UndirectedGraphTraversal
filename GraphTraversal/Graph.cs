using System.Numerics;

namespace GraphTraversal;

public class Graph {
    public struct Edge(int from, int to) {
        public readonly int From = from;
        public readonly int To = to;
    }

    private readonly List<Vector2> _vertices = [];
    private readonly List<Edge> _edges = [];
    private readonly List<LinkedList<int>> _adjacents = [];

    public int Size => _vertices.Count;
    public IEnumerable<Edge> Edges => _edges;

    public Vector2 this[int index] => _vertices[index];

    public int AddVertex(Vector2 vertex) {
        _vertices.Add(vertex);
        _adjacents.Add(new LinkedList<int>());
        return _vertices.Count - 1;
    }

    public void ConnectVertices(int v, int w) {
        _adjacents[v].AddFirst(w);
        _adjacents[w].AddFirst(v);
        _edges.Add(new Edge(v, w));
    }

    public IEnumerable<int> Adjacents (int v) => _adjacents[v];
}
