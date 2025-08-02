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

    private enum Control {
        None,
        VertexDensity,
        EdgeDensity,
        MaxEdgesPerVertex,
    }
    private Control _activeControl = Control.None;

    private enum SearchAlgorithm {
        BreadthFirst,
        DepthFirst,
    }
    private SearchAlgorithm _searchAlgorithm = SearchAlgorithm.DepthFirst;

    private Vector2? _mouse;

    private struct EdgeCoordinates(Vector2 from, Vector2 to) {
        public readonly Vector2 From = from;
        public readonly Vector2 To = to;
    }

    public void Run() {
        Raylib.SetConfigFlags(ConfigFlags.HighDpiWindow | ConfigFlags.VSyncHint | ConfigFlags.ResizableWindow);
        Raylib.InitWindow(ScreenWidth, ScreenHeight, ScreenTitle);
        Raylib.SetTargetFPS(60);

        int? hoveredVertex = null;
        int? startVertex = null;
        int? endVertex = null;

        var generationParams = new GraphGridGenerateParameters {
            Rows = VertexRows,
            Cols = VertexCols,
            VertexGap = VertexGap,
            VertexDensity = 6,
            EdgeDensity = 6,
            MaxEdgesPerVertex = 2,
            Origin = new Vector2(WindowInnerPadding, WindowInnerPadding),
        };

        Graph graph;
        IPaths paths;
        List<int>? path = null;
        List<EdgeCoordinates>? pathEdges = null;

        GenerateGraph();

        while (!Raylib.WindowShouldClose()) {
            var newMouse = Raylib.GetMousePosition();

            if (newMouse != _mouse) {
                for (var i = 0; i < graph.Size; i++) {
                    if (Vector2.Distance(graph[i], newMouse) <= VertexAreaSize) {
                        hoveredVertex = i;
                        break;
                    }

                    hoveredVertex = null;
                }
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

            if (Raylib.IsKeyReleased(KeyboardKey.D)) {
                _searchAlgorithm = SearchAlgorithm.DepthFirst;
                GeneratePaths();
            } else if (Raylib.IsKeyReleased(KeyboardKey.B)) {
                _searchAlgorithm = SearchAlgorithm.BreadthFirst;
                GeneratePaths();
            }

            if (Raylib.IsKeyReleased(KeyboardKey.Q)) {
                ClearSelectedVertices();
            }

            if (Raylib.IsKeyReleased(KeyboardKey.G)) {
                ClearSelectedVertices();
                GenerateGraph();
            }

            if (Raylib.IsMouseButtonReleased(MouseButton.Left) && hoveredVertex != null) {
                if (startVertex == null) {
                    startVertex = hoveredVertex.Value;
                    paths.StartFrom(startVertex.Value);
                }
                else {
                    endVertex = hoveredVertex.Value;
                    SetPathTo(endVertex.Value);
                }
            }

            // Draw
            //----------------------------------------------------------------------------------
            Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.RayWhite);

            foreach (var edge in graph.Edges) {
                Raylib.DrawLineV(graph[edge.From], graph[edge.To], VertexDefaultColor);
            }

            for (var i = 0; i < graph.Size; i++)
                Raylib.DrawCircleV(graph[i], VertexSize, VertexDefaultColor);

            if (hoveredVertex != null && hoveredVertex != startVertex && hoveredVertex != endVertex) {
                Raylib.DrawCircleV(graph[hoveredVertex.Value], VertexAreaSize, VertexHoveredShadowColor);
                Raylib.DrawCircleV(graph[hoveredVertex.Value], VertexSize, VertexHoveredColor);
            }

            if (startVertex != null) {
                Raylib.DrawCircleV(graph[startVertex.Value], VertexAreaSize, VertexSelectedShadowColor);
                Raylib.DrawCircleV(graph[startVertex.Value], VertexSize, VertexSelectedColor);
            }

            if (endVertex != null) {
                Raylib.DrawCircleV(graph[endVertex.Value], VertexAreaSize, VertexSelectedShadowColor);
                Raylib.DrawCircleV(graph[endVertex.Value], VertexSize, VertexSelectedColor);
            }

            if (pathEdges != null)
                foreach (var e in pathEdges)
                    Raylib.DrawLineEx(e.From, e.To, 2f, VertexSelectedColor);

            if (path != null)
                foreach (var v in path)
                    Raylib.DrawCircleV(graph[v], VertexSize, Color.Red);

            Raylib.DrawText($"VertexDensity: {generationParams.VertexDensity}", ControlsPanelPositionX, 20, ControlsTextSize, _activeControl == Control.VertexDensity ? Color.Red : Color.Black);
            Raylib.DrawText($"EdgeDensity: {generationParams.EdgeDensity}", ControlsPanelPositionX, 40, ControlsTextSize, _activeControl == Control.EdgeDensity ? Color.Red : Color.Black);
            Raylib.DrawText($"MaxEdgesPerVertex: {generationParams.MaxEdgesPerVertex}", ControlsPanelPositionX, 60, ControlsTextSize, _activeControl == Control.MaxEdgesPerVertex ? Color.Red : Color.Black);

            Raylib.DrawText($"HoveredVertex: {hoveredVertex}", ControlsPanelPositionX, 100, ControlsTextSize, Color.Black);
            Raylib.DrawText($"StartVertex: {startVertex}", ControlsPanelPositionX, 120, ControlsTextSize, Color.Black);
            Raylib.DrawText($"EndVertex: {endVertex}", ControlsPanelPositionX, 140, ControlsTextSize, Color.Black);

            Raylib.DrawText($"Algorithm: {_searchAlgorithm}", ControlsPanelPositionX, 180, ControlsTextSize, Color.Black);
            Raylib.DrawText($"Path: {path?.Count}", ControlsPanelPositionX, 200, ControlsTextSize, Color.Black);

            Raylib.EndDrawing();
        }

        return;

        void GenerateGraph() {
            graph = GraphGridGenerator.GenerateGraphGrid(generationParams);
            GeneratePaths();
        }

        void GeneratePaths() {
            paths = _searchAlgorithm switch {
                SearchAlgorithm.BreadthFirst => new BreadthFirstPaths(graph),
                SearchAlgorithm.DepthFirst => new DepthFirstPaths(graph),
                _ => throw new NotImplementedException()
            };

            if (startVertex.HasValue)
                paths.StartFrom(startVertex.Value);

            if (endVertex.HasValue)
                SetPathTo(endVertex.Value);
        }

        void ClearSelectedVertices() {
            path = null;
            pathEdges = null;
            startVertex = null;
            endVertex = null;
        }

        void SetPathTo(int target) {
            if (paths.HasPathTo(target)) {
                path = [];
                pathEdges = [];

                path.AddRange(paths.PathTo(target)!);
                for (var i = 1; i < path.Count; i++)
                    pathEdges.Add(new EdgeCoordinates(graph[path[i]], graph[path[i - 1]]));
            }
            else {
                path = null;
                pathEdges = null;
            }

        }
    }
}

