using System;
using System.Collections.Generic;
using Microsoft.Data;
using Microsoft.Data.SqlClient;
using System.Text;
using Microsoft.Extensions.DependencyInjection;

namespace Belus.DataAccess
{
    public class SqlRepositoryFactory : ISqlRepositoryFactory
    {
        private readonly System.Threading.Lock _locker = new();
        private readonly IServiceProvider? _serviceProvider = null;
        private readonly Dictionary<Type, IRepository> _repositories = new Dictionary<Type, IRepository>();
        private readonly Dictionary<Type, Type> _repositoryInterfaceTypeToRepositoryTypeMapping;
        private readonly string _connectionString;
        private readonly string _repositoryNamePrefix = "Sql";
        private readonly string _repositoryNameSuffix = "Repository";
        private bool _disposed;

        public SqlRepositoryFactory(string connectionString)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
            _repositoryInterfaceTypeToRepositoryTypeMapping = RepositoryFactoryHelper.GetRepositoryInterfaceTypeToRepositoryTypeMapping(_repositoryNamePrefix, _repositoryNameSuffix);
        }

        public SqlRepositoryFactory(IServiceProvider serviceProvider, string connectionString)
        {
            _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
            _repositoryInterfaceTypeToRepositoryTypeMapping = RepositoryFactoryHelper.GetRepositoryInterfaceTypeToRepositoryTypeMapping(_repositoryNamePrefix, _repositoryNameSuffix);
        }

        public SqlRepositoryFactory(string connectionString, string repositoryNamePrefix = "Sql", string repositoryNameSuffix = "Repository")
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
            _repositoryInterfaceTypeToRepositoryTypeMapping = RepositoryFactoryHelper.GetRepositoryInterfaceTypeToRepositoryTypeMapping(repositoryNamePrefix, repositoryNameSuffix);
        }

        public SqlRepositoryFactory(IServiceProvider serviceProvider, string connectionString, string repositoryNamePrefix = "Sql", string repositoryNameSuffix = "Repository")
        {
            _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
            _repositoryInterfaceTypeToRepositoryTypeMapping = RepositoryFactoryHelper.GetRepositoryInterfaceTypeToRepositoryTypeMapping(repositoryNamePrefix, repositoryNameSuffix);
        }

        public SqlRepositoryFactory(string connectionString, Dictionary<Type, Type> repositoryInterfaceTypeToRepositoryTypeMapping)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
            _repositoryInterfaceTypeToRepositoryTypeMapping = new Dictionary<Type, Type>(repositoryInterfaceTypeToRepositoryTypeMapping);
        }

        public SqlRepositoryFactory(IServiceProvider serviceProvider, string connectionString, Dictionary<Type, Type> repositoryInterfaceTypeToRepositoryTypeMapping)
        {
            _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
            _repositoryInterfaceTypeToRepositoryTypeMapping = new Dictionary<Type, Type>(repositoryInterfaceTypeToRepositoryTypeMapping);
        }

        public string ConnectionString
        {
            get { return _connectionString; }
            private set { }
        }

        public string Label { get; set; } = String.Empty;

        public int WarningThresholdInMilliseconds { get; set; } = 0;

        public TRepositoryInterface GetRepository<TRepositoryInterface>() where TRepositoryInterface : IRepository
        {
            try
            {
                IRepository repository;

                lock (_locker)
                {
                    //See if we already have an instance of repository for the given repository interface type
                    if (_repositories.TryGetValue(typeof(TRepositoryInterface), out repository))
                    {
                        return (TRepositoryInterface)repository;
                    }

                    //Try to create an instance of repository for the given entity type
                    Type repositoryType;
                    if (_repositoryInterfaceTypeToRepositoryTypeMapping.TryGetValue(typeof(TRepositoryInterface), out repositoryType))
                    {
                        if (_serviceProvider is { })
                        {
                            try
                            {
                                repository = (IRepository)ActivatorUtilities.CreateInstance(_serviceProvider, repositoryType);
                                repository.RepositoryFactory = this;
                                _repositories[typeof(TRepositoryInterface)] = repository;
                                return (TRepositoryInterface)repository;
                            }
                            catch (Exception e)
                            {
                                bool isMultipleConstructors = repositoryType.GetConstructors().Length > 1;
                                if (isMultipleConstructors)
                                {
                                    throw new Exception($"Failed to create an instance of '{repositoryType.Name}' This repository appears to have multiple public constructors which is not allowed for repositories that expect constructor dependency injection. {e.Message}", e);
                                }
                                else
                                {
                                    throw new Exception($"Failed to create an instance of '{repositoryType.Name}' If this repository contains constructor arguments, make sure they are correctly added to dependency injection container. {e.Message}", e);
                                }
                            }
                        }
                        else
                        {
                            repository = (IRepository)Activator.CreateInstance(repositoryType);
                            repository.RepositoryFactory = this;
                            _repositories[typeof(TRepositoryInterface)] = repository;
                            return (TRepositoryInterface)repository;
                        }
                    }
                }

                throw new Exception($"Cannot find matching repository type for repository interface type '{typeof(TRepositoryInterface)}'.");
            }
            catch (Exception e)
            {
                throw new Exception(String.Format("Cannot match interface '{0}' to its repository. Make sure your repository interfaces and repository implementations follow naming conventions, your host application references assemblies containting your entity classes and repository inherits from IRepository. Original error: {1}", typeof(TRepositoryInterface), e.Message));
            }
        }

        //public IUnitOfWork Copy()
        //{
        //    return new SqlUnitOfWork(Connection.ConnectionString, _repositoryInterfaceTypeToRepositoryTypeMapping);
        //}

        public void Dispose(bool disposing)
        {
            if (_disposed)
                return;

            if (disposing)
            {
                // free other managed objects that implement
                // IDisposable only

                try
                {

                }
                catch
                {
                    // do nothing, the objectContext has already been disposed
                }
            }

            // release any unmanaged objects
            // set the object references to null

            _disposed = true;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}