using System.Numerics;

namespace GraphTraversal;

public class GraphGridGenerateParameters {
    public int Rows { get; set; }
    public int Cols { get; set; }
    public int VertexDensity { get; set; }
    public int EdgeDensity { get; set; }
    public int MaxEdgesPerVertex { get; set; }
    public int VertexGap { get; set; }
    public Vector2 Origin { get; set; }
}

public static class GraphGridGenerator {
    public static Graph GenerateGraphGrid(GraphGridGenerateParameters parameters) {
        var rand = new Random();
        var indexGrid = new int?[parameters.Rows, parameters.Cols];

        var vertexDensity =  parameters.VertexDensity / 10f;
        var edgeDensity =  parameters.EdgeDensity / 10f;

        var graph = new Graph();

        for (var r = 0; r < parameters.Rows; r++) {
            for (var c = 0; c < parameters.Cols; c++) {
                if (rand.NextDouble() < vertexDensity) {
                    var v = new Vector2(parameters.Origin.X + c * parameters.VertexGap, parameters.Origin.Y + r * parameters.VertexGap);
                    var id = graph.AddVertex(v);
                    indexGrid[r, c] = id;
                }
            }
        }

        for (var r = 0; r < parameters.Rows; r++) {
            for (var c = 0; c < parameters.Cols; c++) {
                var current = indexGrid[r, c];
                if (current == null)
                    continue;

                var neighbours = new List<int>();

                if (c + 1 < parameters.Cols) {
                    var neighbour = indexGrid[r, c + 1];
                    if (neighbour != null)
                        neighbours.Add(neighbour.Value);
                }

                if (r + 1 < parameters.Rows) {
                    var neighbour = indexGrid[r + 1, c];
                    if (neighbour != null)
                        neighbours.Add(neighbour.Value);
                }

                if (r + 1 < parameters.Rows && c + 1 < parameters.Cols) {
                    var neighbour = indexGrid[r + 1, c + 1];
                    if (neighbour != null)
                        neighbours.Add(neighbour.Value);
                }

                if (r + 1 < parameters.Rows && c - 1 >= 0) {
                    var neighbour = indexGrid[r + 1, c - 1];
                    if (neighbour != null)
                        neighbours.Add(neighbour.Value);
                }

                foreach (var neighbour in neighbours.OrderBy(x => Guid.NewGuid())) {
                    if (rand.NextDouble() < edgeDensity)
                        graph.ConnectVertices(current.Value, neighbour);
                }
            }
        }

        return graph;
    }
}
