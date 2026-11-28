namespace Backend
{
    public class BinaryNode<T>
    {
        public BinaryNode(T value, BinaryNode<T>? left = null, BinaryNode<T>? right = null) 
        {
            Value = value;
            Left = left;
            Right = right;
        }
        
        puclic T? Value { get; set; }
        pucblic BinaryNode<T>? Left { get; set; }
        pucblic BinaryNode<T>? Right { get; set; }

    }
}
