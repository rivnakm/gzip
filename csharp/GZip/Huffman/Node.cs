namespace GZip.Huffman;

public class Node<T> {
    public enum NodeKind {
        Branch,
        Leaf,
    }

    public Node(T symbol) {
        this.Kind = NodeKind.Leaf;
        this.Symbol = symbol;
    }

    public Node(Node<T> left, Node<T> right) {
        this.Kind = NodeKind.Branch;
        this.Left = left;
        this.Right = right;
    }

    public NodeKind Kind { get; set; }
    public T? Symbol { get; set; }
    public Node<T>? Left { get; set; }
    public Node<T>? Right { get; set; }
}
