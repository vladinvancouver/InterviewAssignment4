using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Belus.Common;
using Belus.DataAccess;
using InterviewAssignment4.Common.Exceptions;

namespace InterviewAssignment4.DataAccess.Repositories.UserRepository
{
    public class MemoryUserRepository : IUserRepository
    {
        //To mimic SQL behaviour and force use of add or update methods, objects returned or added should be clones (different reference)

        private readonly List<Objects.User> _data = new();
        private IMemoryRepositoryFactory _repositoryFactory = null!;
        private int _nextId = 1;
        private readonly System.Threading.Lock _locker = new();

        public IRepositoryFactory RepositoryFactory
        {
            get
            {
                return _repositoryFactory;
            }
            set
            {
                _repositoryFactory = (IMemoryRepositoryFactory)value;
            }
        }

        public async Task<Objects.User?> GetByIdAsync(int userId)
        {
            await Task.CompletedTask;

            lock (_locker)
            {
                Objects.User? user = _data.FirstOrDefault(obj => obj.UserId == userId);
                return user?.Clone();
            }
        }

        public async Task<Objects.User?> GetByUserNameAsync(string userName)
        {
            await Task.CompletedTask;

            lock (_locker)
            {
                Objects.User? user = _data.FirstOrDefault(obj => String.Equals(obj.UserName, userName, StringComparison.OrdinalIgnoreCase));
                return user?.Clone();
            }
        }

        public async Task<IEnumerable<Objects.User>> GetAllAsync()
        {
            await Task.CompletedTask;

            lock (_locker)
            {
                return _data.Clone();
            }
        }

        public async Task AddAsync(Objects.User user)
        {
            await Task.CompletedTask;

            lock (_locker)
            {
                if (_data.Any(obj => String.Equals(obj.UserName, user.UserName, StringComparison.OrdinalIgnoreCase)))
                {
                    throw new DuplicateKeyException($"Cannot add user name '{user.UserName}' because it already exists.");
                }

                user.UserId = _nextId++;
                _data.Add(user.Clone());
            }
        }

        public async Task UpdateAsync(Objects.User user)
        {
            await Task.CompletedTask;

            lock (_locker)
            {
                int index = _data.FindIndex(obj => obj.UserId == user.UserId);
                if (index >= 0)
                {
                    if (_data.Any(obj => String.Equals(obj.UserName, user.UserName, StringComparison.OrdinalIgnoreCase) && obj.UserId != user.UserId))
                    {
                        throw new DuplicateKeyException($"Cannot update user name '{user.UserName}' because it already exists.");
                    }

                    _data[index] = user.Clone();
                }
            }
        }

        public async Task DeleteByIdAsync(int userId)
        {
            await Task.CompletedTask;

            lock (_locker)
            {
                _data.RemoveAll(obj => obj.UserId == userId);
            }
        }
    }
}
