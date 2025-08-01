using System.Numerics;
using Raylib_cs;

namespace GraphTraversal;

internal class App {
    private const int VertexRows = 80;
    private const int VertexCols = 100;
    private const int VertexGap = 10;

    private const int WindowInnerPadding = 20;
    private const int ControlsPanelWidth = 200;
    private const int ControlsTextSize = 8;
    private const int ControlsPanelPositionX = WindowInnerPadding * 2 + (VertexCols - 1) * VertexGap;

    private const int ScreenWidth = WindowInnerPadding * 2 + (VertexCols - 1) * VertexGap + ControlsPanelWidth + VertexGap;
    private const int ScreenHeight = WindowInnerPadding * 2 + (VertexRows - 1) * VertexGap;
    private const string ScreenTitle = "GraphEditor";

    private const int VertexSize = 2;
    private const int VertexAreaSize = 6;
    private static readonly Color VertexDefaultColor = Color.DarkGray;
    private static readonly Color VertexHoveredColor = Color.Blue;
    private static readonly Color VertexHoveredShadowColor = Raylib.Fade(VertexHoveredColor, 0.1f);
    private static readonly Color VertexSelectedColor = Color.Red;
    private static readonly Color VertexSelectedShadowColor = Raylib.Fade(VertexSelectedColor, 0.1f);

    private readonly List<Vector2?> _vertices = [];
    private readonly List<List<int>> _adjacents = [];
    private readonly List<Edge> _edges = [];

    private enum Control {
        None,
        VertexDensity,
        EdgeDensity,
        MaxEdgesPerVertex,
    }

    private Control _activeControl = Control.None;

    private Vector2? _mouse = null;

    private class GenerationParams {
        public int VertexDensity { get; set; }
        public int EdgeDensity { get; set; }
        public int MaxEdgesPerVertex { get; set; }
    }

    private readonly struct Edge(int from, int to) {
        public readonly int From = from;
        public readonly int To = to;
    }

    public void Run() {
        Raylib.SetConfigFlags(ConfigFlags.HighDpiWindow | ConfigFlags.VSyncHint | ConfigFlags.ResizableWindow);
        Raylib.InitWindow(ScreenWidth, ScreenHeight, ScreenTitle);
        Raylib.SetTargetFPS(60);

        int? hoveredVertex = null;
        int? startVertex = null;
        int? endVertex = null;

        var generationParams = new GenerationParams {
            VertexDensity = 7,
            EdgeDensity = 4,
            MaxEdgesPerVertex = 2,
        };

        while (!Raylib.WindowShouldClose()) {
            var newMouse = Raylib.GetMousePosition();

            if (newMouse != _mouse) {
                hoveredVertex = _vertices.FindIndex(v => v.HasValue && Vector2.Distance(v.Value, newMouse) <= VertexAreaSize);
                if (hoveredVertex.Value == -1)
                    hoveredVertex = null;
            }

            _mouse = newMouse;

            if (Raylib.IsKeyDown(KeyboardKey.V)) {
                _activeControl = Control.VertexDensity;
                if (Raylib.IsKeyPressed(KeyboardKey.Up)) {
                    generationParams.VertexDensity++;
                    if (generationParams.VertexDensity > 10)
                        generationParams.VertexDensity = 10;
                } else if (Raylib.IsKeyPressed(KeyboardKey.Down)) {
                    generationParams.VertexDensity--;
                    if (generationParams.VertexDensity < 0)
                        generationParams.VertexDensity = 0;
                }
            }
            else if (Raylib.IsKeyDown(KeyboardKey.E)) {
                _activeControl = Control.EdgeDensity;
                if (Raylib.IsKeyPressed(KeyboardKey.Up)) {
                    generationParams.EdgeDensity++;
                    if (generationParams.EdgeDensity > 10)
                        generationParams.EdgeDensity = 10;
                }
                else if (Raylib.IsKeyPressed(KeyboardKey.Down)) {
                    generationParams.EdgeDensity--;
                    if (generationParams.EdgeDensity < 0)
                        generationParams.EdgeDensity = 0;
                }
            }
            else if (Raylib.IsKeyDown(KeyboardKey.R)) {
                _activeControl = Control.MaxEdgesPerVertex;
                if (Raylib.IsKeyPressed(KeyboardKey.Up)) {
                    generationParams.MaxEdgesPerVertex++;
                    if (generationParams.MaxEdgesPerVertex > 4)
                        generationParams.MaxEdgesPerVertex = 4;
                }
                else if (Raylib.IsKeyPressed(KeyboardKey.Down)) {
                    generationParams.MaxEdgesPerVertex--;
                    if (generationParams.MaxEdgesPerVertex < 0)
                        generationParams.MaxEdgesPerVertex = 0;
                }
            }
            else {
                _activeControl = Control.None;
            }

            if (Raylib.IsKeyReleased(KeyboardKey.Q)) {
                startVertex = endVertex = null;
            }

            if (Raylib.IsKeyReleased(KeyboardKey.G)) {
                startVertex = endVertex = null;
                GenerateGridGraph(generationParams);
            }

            if (Raylib.IsKeyReleased(KeyboardKey.G)) {
                GenerateGridGraph(generationParams);
            }

            if (Raylib.IsMouseButtonReleased(MouseButton.Left) && hoveredVertex != null) {
                if (startVertex == null)
                    startVertex = hoveredVertex.Value;
                else
                    endVertex = hoveredVertex.Value;
            }

            // Draw
            //----------------------------------------------------------------------------------
            Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.RayWhite);

            foreach (var edge in _edges) {
                var from = _vertices[edge.From];
                var to = _vertices[edge.To];
                if (from.HasValue && to.HasValue)
                    Raylib.DrawLineV(from.Value, to.Value, VertexDefaultColor);
            }

            for (var i = 0; i < _vertices.Count; i++) {
                var v = _vertices[i];
                if (v.HasValue) {
                    if (i == hoveredVertex) {
                        Raylib.DrawCircleV(v.Value, VertexAreaSize, VertexHoveredShadowColor);
                        Raylib.DrawCircleV(v.Value, VertexSize, VertexHoveredColor);
                    }
                    else if (i == startVertex || i == endVertex) {
                        Raylib.DrawCircleV(v.Value, VertexAreaSize, VertexSelectedShadowColor);
                        Raylib.DrawCircleV(v.Value, VertexSize, VertexSelectedColor);
                    }
                    else {
                        Raylib.DrawCircleV(v.Value, VertexSize, VertexDefaultColor);
                    }
                }
            }

            Raylib.DrawText($"VertexDensity: {generationParams.VertexDensity}", ControlsPanelPositionX, 20, ControlsTextSize, _activeControl == Control.VertexDensity ? Color.Red : Color.Black);
            Raylib.DrawText($"EdgeDensity: {generationParams.EdgeDensity}", ControlsPanelPositionX, 40, ControlsTextSize, _activeControl == Control.EdgeDensity ? Color.Red : Color.Black);
            Raylib.DrawText($"MaxEdgesPerVertex: {generationParams.MaxEdgesPerVertex}", ControlsPanelPositionX, 60, ControlsTextSize, _activeControl == Control.MaxEdgesPerVertex ? Color.Red : Color.Black);

            Raylib.DrawText($"HoveredVertex: {hoveredVertex}", ControlsPanelPositionX, 100, ControlsTextSize, Color.Black);
            Raylib.DrawText($"StartVertex: {startVertex}", ControlsPanelPositionX, 120, ControlsTextSize, Color.Black);
            Raylib.DrawText($"EndVertex: {endVertex}", ControlsPanelPositionX, 140, ControlsTextSize, Color.Black);

            Raylib.EndDrawing();
        }
    }

    private void GenerateGridGraph(GenerationParams generationParams) {
        _vertices.Clear();
        _edges.Clear();
        _adjacents.Clear();

        var rand = new Random();
        var indexGrid = new int?[VertexRows, VertexCols];
        var id = 0;

        var vertexDensity =  generationParams.VertexDensity / 10f;
        var edgeDensity =  generationParams.EdgeDensity / 10f;

        for (var r = 0; r < VertexRows; r++) {
            for (var c = 0; c < VertexCols; c++) {
                if (rand.NextDouble() < vertexDensity) {
                    var pos = new Vector2(WindowInnerPadding + c * VertexGap, WindowInnerPadding + r * VertexGap);
                    _vertices.Add(pos);
                    _adjacents.Add([]);
                    indexGrid[r, c] = id++;
                }
            }
        }

        for (var r = 0; r < VertexRows; r++) {
            for (var c = 0; c < VertexCols; c++) {
                var current = indexGrid[r, c];
                if (current == null)
                    continue;

                var potentialEdges = new List<Edge>();

                if (c + 1 < VertexCols) {
                    var neighbour = indexGrid[r, c + 1];
                    if (neighbour != null)
                        potentialEdges.Add(new Edge(current.Value, neighbour.Value));
                }

                if (r + 1 < VertexRows) {
                    var neighbour = indexGrid[r + 1, c];
                    if (neighbour != null)
                        potentialEdges.Add(new Edge(current.Value, neighbour.Value));
                }

                if (r + 1 < VertexRows && c + 1 < VertexCols) {
                    var neighbour = indexGrid[r + 1, c + 1];
                    if (neighbour != null)
                        potentialEdges.Add(new Edge(current.Value, neighbour.Value));
                }

                if (r + 1 < VertexRows && c - 1 >= 0) {
                    var neighbour = indexGrid[r + 1, c - 1];
                    if (neighbour != null)
                        potentialEdges.Add(new Edge(current.Value, neighbour.Value));
                }

                var vertexEdgesCount = 0;
                foreach (var edge in potentialEdges.OrderBy(x => Guid.NewGuid())) {
                    if (rand.NextDouble() < edgeDensity && vertexEdgesCount < generationParams.MaxEdgesPerVertex) {
                        _edges.Add(edge);
                        _adjacents[edge.From].Add(edge.To);
                        _adjacents[edge.To].Add(edge.From);
                        vertexEdgesCount++;
                    }
                }
            }
        }
    }
}

