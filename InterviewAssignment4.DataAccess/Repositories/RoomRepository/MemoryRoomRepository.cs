using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Belus.DataAccess;
using Belus.Common;
using InterviewAssignment4.Common.Exceptions;

namespace InterviewAssignment4.DataAccess.Repositories.RoomRepository
{
    public class MemoryRoomRepository : IRoomRepository
    {
        //To mimic SQL behaviour and force use of add or update methods, objects returned or added should be clones (different reference)

        private readonly List<DataAccess.Objects.Room> _data = new();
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

        public async Task<Objects.Room?> GetByIdAsync(int roomId)
        {
            await Task.CompletedTask;

            lock(_locker)
            {
                Objects.Room? room = _data.FirstOrDefault(obj => obj.RoomId == roomId);
                return room?.Clone();
            }
        }

        public async Task AddAsync(DataAccess.Objects.Room room)
        {
            await Task.CompletedTask;

            lock (_locker)
            {
                if (_data.Any(obj => obj.RoomName.ToUpperInvariant() == room.RoomName.ToUpperInvariant()))
                {
                    DuplicateKeyException exception = new($"Cannot add room name '{room.RoomName}' because it already exists.");
                    throw exception;
                }

                room.RoomId = _nextId++;
                _data.Add(room.Clone());
            }
        }

        public async Task UpdateAsync(DataAccess.Objects.Room room)
        {
            await Task.CompletedTask;

            lock (_locker)
            {
                int index = _data.FindIndex(obj => obj.RoomId == room.RoomId);
                if (index >= 0)
                {
                    if (_data.Any(obj => obj.RoomName.ToUpperInvariant() == room.RoomName.ToUpperInvariant() && obj.RoomId != room.RoomId))
                    {
                        DuplicateKeyException exception = new($"Cannot update room name '{room.RoomName}' because it already exists.");
                        throw exception;
                    }

                    _data[index] = room.Clone();
                }
            }
        }

        public async Task DeleteByIdAsync(int roomId)
        {
            await Task.CompletedTask;

            lock (_locker)
            {
                _data.RemoveAll(obj => obj.RoomId == roomId);
            }
        }

        public async Task<IEnumerable<DataAccess.Objects.Room>> GetAllAsync()
        {
            await Task.CompletedTask;

            lock (_locker)
            {
                return _data.Clone();
            }
        }
    }
}
