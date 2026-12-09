using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Belus.DataAccess
{
    public interface ICache<T>
    {
        bool IsExpired();

        Task<IEnumerable<T>> GetAsync();

        Task SetAsync(IEnumerable<T> data);

        Task ClearAsync();
    }
}
