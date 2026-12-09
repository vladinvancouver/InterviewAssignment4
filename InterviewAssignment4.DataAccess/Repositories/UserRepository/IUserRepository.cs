using System.Collections.Generic;
using System.Threading.Tasks;
using Belus.DataAccess;

namespace InterviewAssignment4.DataAccess.Repositories.UserRepository
{
    public interface IUserRepository : IRepository
    {
        Task<Objects.User?> GetByIdAsync(int userId);

        Task<Objects.User?> GetByUserNameAsync(string userName);

        Task<IEnumerable<Objects.User>> GetAllAsync();

        Task AddAsync(Objects.User user);

        Task UpdateAsync(Objects.User user);

        Task DeleteByIdAsync(int userId);
    }
}
