using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Belus.DataAccess;

namespace InterviewAssignment4.DataAccess.Repositories.RoomRepository
{
    public interface IRoomRepository : IRepository
    {
        Task<Objects.Room?> GetByIdAsync(int roomId);

        Task<IEnumerable<Objects.Room>> GetAllAsync();

        Task AddAsync(Objects.Room room);

        Task UpdateAsync(Objects.Room room);

        Task DeleteByIdAsync(int roomId);
    }
}
