namespace GraphTraversal;

public interface IPaths {
    void StartFrom(int source);
    bool HasPathTo(int target);
    IEnumerable<int>? PathTo(int target);
}
