using System;
using System.Collections.Generic;
using System.Text;

namespace Belus.DataAccess
{
    /// <summary>
    /// Creates shared data for in-memory repositories.
    /// </summary>
    public interface IMemoryDataContext
    {
        /// <summary>
        /// Gets or creates the in-memory list for a specific entity type.
        /// </summary>
        List<T> GetCollection<T>() where T : class;

        /// <summary>
        /// Single global synchronization lock for all in-memory collections.
        /// </summary>
        System.Threading.Lock Locker { get; }
    }
}
