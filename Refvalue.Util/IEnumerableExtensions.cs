using System;
using System.Collections.Generic;
using System.Linq;

namespace Refvalue.Util
{
    /// <summary>
    /// Extensions for IEnumerable&lt;T&gt;.
    /// </summary>
    public static class IEnumerableExtensions
    {
        /// <summary>
        /// Walks a tree.
        /// </summary>
        /// <param name="nodes">The nodes</param>
        /// <param name="predicate">The predicate that determines whether to iterate a node</param>
        /// <returns>The items</returns>
        public static IEnumerable<TreeNodeInfo<T>> WalkTree<T>(this IEnumerable<T> nodes, Func<TreeNodeInfo<T>, bool>? predicate = default)
            where T : class, IWalkable<T> => nodes.SelectMany(a => a.WalkTree(predicate));

        /// <summary>
        /// Transforms enumerable hierarchical nodes into those of another type.
        /// </summary>
        /// <typeparam name="TSourceNode">The type of a source node</typeparam>
        /// <typeparam name="TDestinationNode">The type of a destination node</typeparam>
        /// <param name="sourceNodes">The source nodes</param>
        /// <param name="generator">The generator for transformation from a source node to a destination node</param>
        /// <param name="predicate">The predicate that determines whether to iterate a node</param>
        /// <param name="pairCallback">A callback that handles every pair generation</param>
        /// <returns></returns>
        public static List<TDestinationNode> TransformHierarchicalNodes<TSourceNode, TDestinationNode>(this IEnumerable<TSourceNode> sourceNodes, Func<TreeNodeInfo<TSourceNode>, TDestinationNode> generator, Func<TreeNodeInfo<TSourceNode>, bool>? predicate = default, Action<TreeNodeInfo<TSourceNode>, TreeNodeInfo<TDestinationNode>>? pairCallback = default)
            where TSourceNode : class, IWalkable<TSourceNode>
            where TDestinationNode : class
        {
            _ = (sourceNodes, generator) switch
            {
                (null, _) => throw new ArgumentNullException(nameof(sourceNodes)),
                (_, null) => throw new ArgumentNullException(nameof(generator)),
                _ => default(bool)
            };

            var result = new List<TDestinationNode>();
            var parentMapping = new Dictionary<TSourceNode, IAddChild<TDestinationNode>>();

            foreach (var item in sourceNodes.WalkTree(predicate))
            {
                var destination = generator.Invoke(item);

                if (destination is IAddChild<TDestinationNode> hierarchical)
                {
                    parentMapping[item.Node] = hierarchical;
                }

                // Top-most node.
                if (item.Parent is null)
                {
                    result.Add(destination);
                    pairCallback?.Invoke(item, new TreeNodeInfo<TDestinationNode>(item.Path, destination, null));
                    continue;
                }

                // Normal node.
                var destinationParent = parentMapping[item.Parent];

                destinationParent.AddChild(destination);
                pairCallback?.Invoke(item, new TreeNodeInfo<TDestinationNode>(item.Path, destination, (TDestinationNode)destinationParent));
            }

            return result;
        }

        /// <summary>
        /// Assignes the nodes of a source tree to those of another tree at the same level.
        /// </summary>
        /// <typeparam name="TSourceNode">The type of a source node</typeparam>
        /// <typeparam name="TDestinationNode">The type of a destination node</typeparam>
        /// <param name="sourceNodes">The source nodes</param>
        /// <param name="destinationNodes">The destination nodes</param>
        /// <param name="assigner">A handler to assign a source node to a destination node</param>
        public static void AssignHierarchicalNodes<TSourceNode, TDestinationNode>(this IEnumerable<TSourceNode> sourceNodes, IEnumerable<TDestinationNode> destinationNodes, Action<TreeNodeInfo<TSourceNode>, TreeNodeInfo<TDestinationNode>> assigner)
            where TSourceNode : class, IWalkable<TSourceNode>
            where TDestinationNode : class, IWalkable<TDestinationNode>
        {
            _ = (sourceNodes, assigner) switch
            {
                (null, _) => throw new ArgumentNullException(nameof(sourceNodes)),
                (_, null) => throw new ArgumentNullException(nameof(assigner)),
                _ => default(bool)
            };

            var flatSourceNodes = sourceNodes.WalkTree();
            var flatDestinationNodes = destinationNodes.WalkTree();
            var joinedNodes = flatSourceNodes.Join(
                flatDestinationNodes,
                a => a.Path,
                a => a.Path,
                (a, b) => (a, b)
            );

            foreach (var (source, destination) in joinedNodes)
            {
                assigner.Invoke(source, destination);
            }
        }
    }
}
