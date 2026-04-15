using System;
using System.Collections.Generic;

namespace Refvalue.Util
{
    /// <summary>
    /// Supports walking a dervived object as a tree.
    /// </summary>
    /// <typeparam name="T">The type of a node</typeparam>
    public interface IWalkable<T> : IHasName where T : class, IHasName, IWalkable<T>
    {
        /// <summary>
        /// Walks the tree.
        /// </summary>
        /// <param name="predicate">The predicate that determines whether to iterate a node</param>
        /// <returns>The items</returns>
        IEnumerable<TreeNodeInfo<T>> WalkTree(Func<TreeNodeInfo<T>, bool>? predicate = default) => HierarchyUtil.WalkTree((T)this, predicate);
    }
}
