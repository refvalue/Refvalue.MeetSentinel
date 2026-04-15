using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;

namespace Refvalue.Util
{
    /// <summary>
    /// Extends the ObservableCollection to support AddRange.
    /// </summary>
    /// <typeparam name="T">The element type</typeparam>
    public class PerformanceObservableCollection<T> : ObservableCollection<T>, IPerformanceList<T>
    {
        /// <summary>
        /// Creates an instance.
        /// </summary>
        public PerformanceObservableCollection()
        {
        }

        /// <summary>
        /// Creates an instance.
        /// </summary>
        /// <param name="list">The list</param>
        public PerformanceObservableCollection(List<T> list) : base(list)
        {
        }

        /// <summary>
        /// Creates an instance.
        /// </summary>
        /// <param name="collection">The collection</param>
        public PerformanceObservableCollection(IEnumerable<T> collection) : base(collection)
        {
        }

        /// <summary>
        /// Add a number of items.
        /// </summary>
        /// <param name="collection">The collection</param>
        public void AddRange(IEnumerable<T> collection)
        {
            if (collection is null)
            {
                throw new ArgumentNullException(nameof(collection));
            }

            foreach (var item in collection)
            {
                Items.Add(item);
            }

            OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
        }
    }
}
