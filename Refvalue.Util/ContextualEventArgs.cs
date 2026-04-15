using System;

namespace Refvalue.Util
{
    /// <summary>
    /// An EventArgs class with contextual data.
    /// </summary>
    public class ContextualEventArgs : EventArgs
    {
        /// <summary>
        /// The event args.
        /// </summary>
        public EventArgs Args { get; }

        /// <summary>
        /// The context.
        /// </summary>
        public object? Context { get; }

        /// <summary>
        /// Creates an instance.
        /// </summary>
        /// <param name="args">The event args</param>
        /// <param name="context">The context</param>
        public ContextualEventArgs(EventArgs args, object? context)
        {
            Context = context;
            Args = args;
        }
    }
}
