using System;
using System.Threading.Tasks;
using Belus.DataAccess;
using InterviewAssignment4.DataAccess.Repositories.UserRepository;
using Microsoft.AspNetCore.Identity;

namespace InterviewAssignment4.Business.Rules
{
    public static class UserRules
    {
        private static readonly PasswordHasher<DataAccess.Objects.User> _passwordHasher = new();

        public static async Task AddAsync(StorageService storageService, string userName, string displayName, string password)
        {
            IUserRepository userRepository = storageService.RepositoryFactory.GetRepository<IUserRepository>();

            DataAccess.Objects.User user = new() { UserName = userName, DisplayName = displayName };
            user.PasswordHash = _passwordHasher.HashPassword(user, password);

            await userRepository.AddAsync(user);
        }

        public static async Task<DataTransfer.Objects.User?> GetByIdAsync(StorageService storageService, int userId)
        {
            IUserRepository userRepository = storageService.RepositoryFactory.GetRepository<IUserRepository>();

            DataAccess.Objects.User? user = await userRepository.GetByIdAsync(userId);

            return user is null ? null : MapDataAccessUserToDataTransferUser(user);
        }

        /// <summary>
        /// Returns the user when the user name and password match, otherwise null.
        /// </summary>
        public static async Task<DataTransfer.Objects.User?> VerifyCredentialsAsync(StorageService storageService, string userName, string password)
        {
            IUserRepository userRepository = storageService.RepositoryFactory.GetRepository<IUserRepository>();

            DataAccess.Objects.User? user = await userRepository.GetByUserNameAsync(userName.Trim());
            if (user is null)
            {
                return null;
            }

            if (_passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password) == PasswordVerificationResult.Failed)
            {
                return null;
            }

            return MapDataAccessUserToDataTransferUser(user);
        }

        private static DataTransfer.Objects.User MapDataAccessUserToDataTransferUser(DataAccess.Objects.User user)
        {
            return new DataTransfer.Objects.User()
            {
                UserId = user.UserId,
                UserName = user.UserName,
                DisplayName = user.DisplayName
            };
        }
    }
}
