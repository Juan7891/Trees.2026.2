namespace Backend;

public static class BinaryTreeOps
{
    public static void PreOrder<T>(BinaryNode<T>? node, Action<T> visit) 
    {
        if (node == null) return; 
        visit(node.Value!);
        PreOrder(node.Left, visit);
        PreOrder(node.Right, visit);
    }

    public static void InOrder<T>(BinaryNode<T>? node, Action<T> visit)
    {
        if (node == null) return;
        InOrder(node.Left, visit);
        visit(node.Value!);
        InOrder(node.Right, visit);
    }

    public static void PostOrder<T>(BinaryNode<T>? node, Action<T> visit)
    {
        if (node == null) return;
        PostOrder(node.Left, visit);
        PostOrder(node.Right, visit);
        visit(node.Value!);
    }

}
