using Belus.Common;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Belus.DataAccess
{
    /// <summary>
    /// This cache is useful to store cached data access objects from frequently run queries. When setting up this cache, you specify an action that
    /// will pull data from a data source and populate the cache. The cache is updated only when GetAsync() method is called and data has expired.
    /// Alternatively, you can push data into the cache via the SetAsync method.
    /// </summary>
    public class ActionCache<T> : ICache<T>
    {
        //Got to lock data otherwise another thread could get incorrect data while cache is updating (old data removed and new data added en masse).

        private List<T> _data = new List<T>();
        private readonly System.Threading.Lock _locker = new();
        private Func<Task<IEnumerable<T>>> _getDataActionAsync;
        private TimeSpan _expirationPeriod;
        private DateTime _lastUpdatedUtcDate = DateTime.SpecifyKind(DateTime.MinValue, DateTimeKind.Utc);

        public ActionCache(Func<Task<IEnumerable<T>>> getDataActionAsync, TimeSpan expirationPeriod)
        {
            _getDataActionAsync = getDataActionAsync;
            _expirationPeriod = expirationPeriod;
        }

        public bool IsExpired()
        {
            if (SystemTime.UtcNow.Subtract(_lastUpdatedUtcDate) > _expirationPeriod)
            {
                return true;
            }

            return false;
        }

        public async Task<IEnumerable<T>> GetAsync()
        {
            if (IsExpired())
            {
                IEnumerable<T> data = await _getDataActionAsync();
                await SetAsync(data);
            }

            lock(_locker)
            {
                // Inside a lock, return a copy to prevent the caller from holding a reference to the live collection after the lock is released.
                return _data.ToArray();
            }
        }

        public async Task SetAsync(IEnumerable<T> data)
        {
            await Task.CompletedTask;
            lock(_locker)
            {
                _lastUpdatedUtcDate = SystemTime.UtcNow;
                _data.Clear();
                _data.AddRange(data);
            }
        }

        public async Task ClearAsync()
        {
            await Task.CompletedTask;
            lock (_locker)
            {
                _lastUpdatedUtcDate = DateTime.MinValue;
                _data.Clear();
            }
        }
    }
}
