using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace Refvalue.Util
{
    /// <summary>
    /// Utilities for WPF hierarchy.
    /// </summary>
    public static class HierarchyUtil
    {
        /// <summary>
        /// Retrieves the first parent of the specified type.
        /// </summary>
        /// <typeparam name="TParent">The parent type</typeparam>
        /// <param name="reference">The dependency object</param>
        /// <returns>The first parent</returns>
        public static TParent? GetFirstParent<TParent>(DependencyObject reference)
            where TParent : DependencyObject
        {
            var current = reference;

            while ((current = VisualTreeHelper.GetParent(current)) is not null)
            {
                if (current is TParent parent)
                {
                    return parent;
                }
            }

            return default;
        }

        /// <summary>
        /// Walks a tree.
        /// </summary>
        /// <typeparam name="TNode">The type of a node</typeparam>
        /// <param name="node">The node</param>
        /// <param name="predicate">The predicate that determines whether to iterate a node</param>
        /// <returns>The items</returns>
        public static IEnumerable<TreeNodeInfo<TNode>> WalkTree<TNode>(TNode node, Func<TreeNodeInfo<TNode>, bool>? predicate = default)
            where TNode : class, IHasName
        {
            var cache = new List<TreeNodeInfo<TNode>>() { new TreeNodeInfo<TNode>(node.Name ?? string.Empty, node, default) };

            for (int i = 0; i < cache.Count; i++)
            {
                if (!(predicate?.Invoke(cache[i])).GetValueOrDefault(true))
                {
                    continue;
                }

                yield return cache[i];

                if (cache[i].Node is IGetChildren<TNode> hierarchical)
                {
                    cache.AddRange(hierarchical.GetChildren().Select(a => new TreeNodeInfo<TNode>(string.Join("/", cache[i].Path, a.Name), a, cache[i].Node)));
                }
            }
        }
    }
}
