using System;
using System.Collections.Generic;
using System.Text;

namespace Belus.DataAccess
{
    public interface IRepository
    {
        IRepositoryFactory? RepositoryFactory { get; set; }
    }
}
