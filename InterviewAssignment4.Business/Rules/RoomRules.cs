using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using Belus.DataAccess;
using InterviewAssignment4.DataAccess.Repositories.RoomRepository;

namespace InterviewAssignment4.Business.Rules
{
    public static class RoomRules
    {
        public static async Task<IEnumerable<DataTransfer.Objects.Room>> GetAllAsync(StorageService storageService)
        {
            IRoomRepository roomRepository = storageService.RepositoryFactory.GetRepository<IRoomRepository>();

            return (await roomRepository.GetAllAsync()).OrderBy(obj => obj.RoomName).Select(obj => MapDataAccessRoomToDataTransferRoom(obj));
        }

        public static async Task<DataTransfer.Objects.Room> AddAsync(StorageService storageService, string roomName)
        {
            if (String.IsNullOrWhiteSpace(roomName))
            {
                throw new ArgumentException("Room name is required.", nameof(roomName));
            }

            IRoomRepository roomRepository = storageService.RepositoryFactory.GetRepository<IRoomRepository>();

            DataAccess.Objects.Room room = new() { RoomName = roomName.Trim() };
            await roomRepository.AddAsync(room);

            return MapDataAccessRoomToDataTransferRoom(room);
        }

        private static DataTransfer.Objects.Room MapDataAccessRoomToDataTransferRoom(DataAccess.Objects.Room room)
        {
            return new DataTransfer.Objects.Room()
            {
                RoomId = room.RoomId,
                RoomName = room.RoomName
            };
        }
    }
}
