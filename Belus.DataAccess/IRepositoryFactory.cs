using System;
using System.Collections.Generic;
using System.Text;

namespace Belus.DataAccess
{
    public interface IRepositoryFactory : IDisposable
    {
        TRepositoryInterface GetRepository<TRepositoryInterface>() where TRepositoryInterface : IRepository;
        string Label { get; set; }
    }
}