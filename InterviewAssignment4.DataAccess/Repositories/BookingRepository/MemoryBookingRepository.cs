using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Belus.Common;
using Belus.DataAccess;
using InterviewAssignment4.Common.Exceptions;

namespace InterviewAssignment4.DataAccess.Repositories.BookingRepository
{
    public class MemoryBookingRepository : IBookingRepository
    {
        //To mimic SQL behaviour and force use of add or update methods, objects returned or added should be clones (different reference)

        private readonly List<Objects.Booking> _data = new();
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

        public async Task<Objects.Booking?> GetByIdAsync(int bookingId)
        {
            await Task.CompletedTask;

            lock (_locker)
            {
                Objects.Booking? booking = _data.FirstOrDefault(obj => obj.BookingId == bookingId);
                return booking?.Clone();
            }
        }

        public async Task<IEnumerable<Objects.Booking>> GetAllAsync()
        {
            await Task.CompletedTask;

            lock (_locker)
            {
                return _data.Clone();
            }
        }

        public async Task AddAsync(Objects.Booking booking)
        {
            await Task.CompletedTask;

            //The overlap check and the add share one lock so that two simultaneous requests cannot both succeed.
            lock (_locker)
            {
                booking.BookingId = 0;
                ThrowIfOverlapping(booking);

                booking.BookingId = _nextId++;
                _data.Add(booking.Clone());
            }
        }

        public async Task UpdateAsync(Objects.Booking booking)
        {
            await Task.CompletedTask;

            lock (_locker)
            {
                int index = _data.FindIndex(obj => obj.BookingId == booking.BookingId);
                if (index >= 0)
                {
                    ThrowIfOverlapping(booking);
                    _data[index] = booking.Clone();
                }
            }
        }

        public async Task DeleteByIdAsync(int bookingId)
        {
            await Task.CompletedTask;

            lock (_locker)
            {
                _data.RemoveAll(obj => obj.BookingId == bookingId);
            }
        }

        //Callers must hold the lock.
        private void ThrowIfOverlapping(Objects.Booking booking)
        {
            //A booking may start at the moment another one ends.
            bool isOverlapping = _data.Any(obj => obj.BookingId != booking.BookingId
                && obj.RoomId == booking.RoomId
                && obj.StartTime < booking.EndTime
                && booking.StartTime < obj.EndTime);

            if (isOverlapping)
            {
                throw new BookingConflictException("The room is already booked during that time.");
            }
        }
    }
}
