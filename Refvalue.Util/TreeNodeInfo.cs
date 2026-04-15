namespace Refvalue.Util
{
    /// <summary>
    /// A tree node information.
    /// </summary>
    /// <typeparam name="TNode">The type of a node</typeparam>
    public class TreeNodeInfo<TNode> where TNode : class
    {
        /// <summary>
        /// The path of the node.
        /// </summary>
        public string Path { get; }

        /// <summary>
        /// The node.
        /// </summary>
        public TNode Node { get; }

        /// <summary>
        /// The parent node.
        /// </summary>
        public TNode? Parent { get; }

        /// <summary>
        /// Creates an instance.
        /// </summary>
        /// <param name="path">The path</param>
        /// <param name="node">The node</param>
        /// <param name="parent">The parent node</param>
        public TreeNodeInfo(string path, TNode node, TNode? parent)
        {
            Path = path;
            Node = node;
            Parent = parent;
        }
    }
}
