namespace Backend;

public static class BinarySearchTree<T> where T : IComparable<T> 
{
    public static BinaryNode<T>? Root { get; private set; }

    public static BinaryNode<T> Insert(BinaryNode<T> node, T value) 
    {
        if (node == null) 
        {
            return new BinaryNode<T>(value);
        }

        int conparison = value.CompareTo(node.Value);

        if (conparison < 0)
        {
            node.Left = Insert(node.Left!, value);
        }

        if (conparison > 0) 
        {
            node.Right = Insert(node.Right!, value);
        }

        return node;



    }
}
