using System.Collections.Generic;
using System.Threading.Tasks;
using Belus.DataAccess;

namespace InterviewAssignment4.DataAccess.Repositories.BookingRepository
{
    public interface IBookingRepository : IRepository
    {
        Task<Objects.Booking?> GetByIdAsync(int bookingId);

        Task<IEnumerable<Objects.Booking>> GetAllAsync();

        /// <summary>
        /// Adds the booking. Throws BookingConflictException when the room is already booked for any part of that time.
        /// </summary>
        Task AddAsync(Objects.Booking booking);

        /// <summary>
        /// Updates the booking. Throws BookingConflictException when the room is already booked for any part of that time.
        /// </summary>
        Task UpdateAsync(Objects.Booking booking);

        Task DeleteByIdAsync(int bookingId);
    }
}
