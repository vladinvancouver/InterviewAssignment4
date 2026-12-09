using System;
using System.Collections.Generic;
using System.Text;

namespace Belus.DataAccess
{
    public interface IMemoryRepositoryFactory : IRepositoryFactory
    {
        /// <summary>
        /// The shared memory context shared by all repositories created by this factory.
        /// </summary>
        IMemoryDataContext SharedData { get; }
    }
}
