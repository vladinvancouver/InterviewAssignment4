using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Text;

namespace Belus.DataAccess
{
    public interface ISqlRepositoryFactory : IRepositoryFactory
    {
        public string ConnectionString { get; }
        public int WarningThresholdInMilliseconds { get; }
    }
}
