using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;

namespace Belus.DataAccess
{
    /// <summary>
    /// Creates shared data for in-memory repositories.
    /// </summary>
    public class MemoryDataContext : IMemoryDataContext
    {
        private readonly ConcurrentDictionary<Type, object> _collections = new();

        /// <summary>
        /// Global lock object protecting all collections across the data context.
        /// </summary>
        public System.Threading.Lock Locker { get; } = new();

        public List<T> GetCollection<T>() where T : class
        {
            return (List<T>)_collections.GetOrAdd(typeof(T), _ => new List<T>());
        }
    }
}
