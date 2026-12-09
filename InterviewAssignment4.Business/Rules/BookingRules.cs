using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Belus.Common;
using Belus.DataAccess;
using InterviewAssignment4.DataAccess.Repositories.BookingRepository;
using InterviewAssignment4.DataAccess.Repositories.RoomRepository;
using InterviewAssignment4.DataAccess.Repositories.UserRepository;

namespace InterviewAssignment4.Business.Rules
{
    public static class BookingRules
    {
        /// <summary>
        /// Returns bookings that have not ended yet, earliest first.
        /// </summary>
        public static async Task<IEnumerable<DataTransfer.Objects.Booking>> GetUpcomingAsync(StorageService storageService)
        {
            IBookingRepository bookingRepository = storageService.RepositoryFactory.GetRepository<IBookingRepository>();
            IUserRepository userRepository = storageService.RepositoryFactory.GetRepository<IUserRepository>();

            DateTimeOffset now = new(SystemTime.UtcNow);
            Dictionary<int, string> displayNames = (await userRepository.GetAllAsync()).ToDictionary(obj => obj.UserId, obj => obj.DisplayName);

            return (await bookingRepository.GetAllAsync())
                .Where(obj => obj.EndTime > now)
                .OrderBy(obj => obj.StartTime)
                .Select(obj => MapDataAccessBookingToDataTransferBooking(obj, displayNames.GetValueOrDefault(obj.UserId, String.Empty)))
                .ToList();
        }

        /// <summary>
        /// Returns the user's bookings that have not ended yet, earliest first.
        /// </summary>
        public static async Task<IEnumerable<DataTransfer.Objects.Booking>> GetUpcomingByUserIdAsync(StorageService storageService, int userId)
        {
            return (await GetUpcomingAsync(storageService)).Where(obj => obj.UserId == userId).ToList();
        }

        public static async Task<DataTransfer.Objects.Booking> AddAsync(StorageService storageService, int userId, DataTransfer.Objects.CreateBookingRequest request)
        {
            ThrowIfEndNotAfterStart(request);
            ThrowIfStartInPast(request);
            await ThrowIfRoomMissingAsync(storageService, request.RoomId);

            IUserRepository userRepository = storageService.RepositoryFactory.GetRepository<IUserRepository>();
            DataAccess.Objects.User user = await userRepository.GetByIdAsync(userId)
                ?? throw new ArgumentException("User does not exist.");

            DataAccess.Objects.Booking booking = new()
            {
                RoomId = request.RoomId,
                UserId = userId,
                StartTime = request.StartTime.ToUniversalTime(),
                EndTime = request.EndTime.ToUniversalTime()
            };

            IBookingRepository bookingRepository = storageService.RepositoryFactory.GetRepository<IBookingRepository>();
            await bookingRepository.AddAsync(booking);

            return MapDataAccessBookingToDataTransferBooking(booking, user.DisplayName);
        }

        /// <summary>
        /// Returns null when the user has no upcoming booking with that ID.
        /// </summary>
        public static async Task<DataTransfer.Objects.Booking?> UpdateAsync(StorageService storageService, int userId, int bookingId, DataTransfer.Objects.CreateBookingRequest request)
        {
            DataAccess.Objects.Booking? booking = await GetOwnUpcomingAsync(storageService, userId, bookingId);
            if (booking is null)
            {
                return null;
            }

            ThrowIfEndNotAfterStart(request);

            //A booking that is in progress keeps its start time, so only a changed start time is checked.
            if (request.StartTime != booking.StartTime)
            {
                ThrowIfStartInPast(request);
            }

            if (request.EndTime <= new DateTimeOffset(SystemTime.UtcNow))
            {
                throw new ArgumentException("End time cannot be in the past.");
            }

            await ThrowIfRoomMissingAsync(storageService, request.RoomId);

            booking.RoomId = request.RoomId;
            booking.StartTime = request.StartTime.ToUniversalTime();
            booking.EndTime = request.EndTime.ToUniversalTime();

            IBookingRepository bookingRepository = storageService.RepositoryFactory.GetRepository<IBookingRepository>();
            await bookingRepository.UpdateAsync(booking);

            IUserRepository userRepository = storageService.RepositoryFactory.GetRepository<IUserRepository>();
            string displayName = (await userRepository.GetByIdAsync(userId))?.DisplayName ?? String.Empty;

            return MapDataAccessBookingToDataTransferBooking(booking, displayName);
        }

        /// <summary>
        /// Returns false when the user has no upcoming booking with that ID.
        /// </summary>
        public static async Task<bool> DeleteAsync(StorageService storageService, int userId, int bookingId)
        {
            if (await GetOwnUpcomingAsync(storageService, userId, bookingId) is null)
            {
                return false;
            }

            IBookingRepository bookingRepository = storageService.RepositoryFactory.GetRepository<IBookingRepository>();
            await bookingRepository.DeleteByIdAsync(bookingId);

            return true;
        }

        //Users may only change their own bookings, and only ones that have not ended.
        private static async Task<DataAccess.Objects.Booking?> GetOwnUpcomingAsync(StorageService storageService, int userId, int bookingId)
        {
            IBookingRepository bookingRepository = storageService.RepositoryFactory.GetRepository<IBookingRepository>();
            DataAccess.Objects.Booking? booking = await bookingRepository.GetByIdAsync(bookingId);

            if (booking is null || booking.UserId != userId || booking.EndTime <= new DateTimeOffset(SystemTime.UtcNow))
            {
                return null;
            }

            return booking;
        }

        private static void ThrowIfEndNotAfterStart(DataTransfer.Objects.CreateBookingRequest request)
        {
            if (request.EndTime <= request.StartTime)
            {
                throw new ArgumentException("End time must be after start time.");
            }
        }

        private static void ThrowIfStartInPast(DataTransfer.Objects.CreateBookingRequest request)
        {
            if (request.StartTime < new DateTimeOffset(SystemTime.UtcNow))
            {
                throw new ArgumentException("Start time cannot be in the past.");
            }
        }

        private static async Task ThrowIfRoomMissingAsync(StorageService storageService, int roomId)
        {
            IRoomRepository roomRepository = storageService.RepositoryFactory.GetRepository<IRoomRepository>();
            if (await roomRepository.GetByIdAsync(roomId) is null)
            {
                throw new ArgumentException("Room does not exist.");
            }
        }

        private static DataTransfer.Objects.Booking MapDataAccessBookingToDataTransferBooking(DataAccess.Objects.Booking booking, string userDisplayName)
        {
            return new DataTransfer.Objects.Booking()
            {
                BookingId = booking.BookingId,
                RoomId = booking.RoomId,
                UserId = booking.UserId,
                UserDisplayName = userDisplayName,
                StartTime = booking.StartTime,
                EndTime = booking.EndTime
            };
        }
    }
}
