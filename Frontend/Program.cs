//         1
//       /   \
//      2     3
//     / \     \
//    4   5     6

using Backend;

var root = new BinaryNode<int>(1,
    new BinaryNode<int>(2, new BinaryNode<int>(4), new BinaryNode<int>(5)),
    new BinaryNode<int>(3, null, new BinaryNode<int>(6)));

Console.WriteLine("Pre-Order =>");
BinaryTreeOps.PreOrder (root, x => Console.Write($"{x}\t"));
Console.WriteLine("\nIn-Order =>");
BinaryTreeOps.InOrder(root, x => Console.Write($"{x}\t"));
Console.WriteLine("\nPost-Order =>");
BinaryTreeOps.PostOrder(root, x => Console.Write($"{x}\t"));