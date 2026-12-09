using System;
using Belus.Common;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Belus.DataAccess
{
    /// <summary>
    /// This cache is a simple cache where it is your responsibility to load the cache and clear it.
    /// </summary>
    public class BasicCache<T> : ICache<T>
    {
        //Got to lock data otherwise another thread could get incorrect data while cache is updating (old data removed and new data added en masse).

        private List<T> _data = new List<T>();
        private readonly System.Threading.Lock _locker = new();
        private TimeSpan _expirationPeriod;
        private DateTime _lastUpdatedUtcDate = DateTime.SpecifyKind(DateTime.MinValue, DateTimeKind.Utc);

        public BasicCache(TimeSpan expirationPeriod)
        {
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
            await Task.CompletedTask;
            lock (_locker)
            {
                if (IsExpired())
                {
                    Internal_Clear();
                }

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
            Internal_Clear();
        }

        private void Internal_Clear()
        {
            lock (_locker)
            {
                _lastUpdatedUtcDate = DateTime.MinValue;
                _data.Clear();
            }
        }
    }
}
