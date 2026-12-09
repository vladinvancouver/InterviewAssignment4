import { formatBookingTime } from './format'
import type { Booking, Room } from './types'
import { useApi } from './useApi'

export default function MyBookings() {
  const bookings = useApi<Booking[]>('/api/v2/bookings/GetMine')
  const rooms = useApi<Room[]>('/api/v2/rooms/GetAll')

  const hasFailed = bookings.hasFailed || rooms.hasFailed
  const isLoading = !hasFailed && (!bookings.data || !rooms.data)

  return (
    <>
      <div className="screen-heading">
        <h2>My bookings</h2>
        <a href="#/rooms">Book a room</a>
      </div>

      {isLoading && <p>Loading bookings...</p>}
      {hasFailed && <p role="alert">Could not load your bookings.</p>}
      {bookings.data?.length === 0 && <p>You have no upcoming bookings.</p>}

      {bookings.data && rooms.data && (
        <ul className="rooms">
          {bookings.data.map((booking) => (
            <li key={booking.bookingId}>
              <div className="room-heading">
                <div>
                  <strong>{rooms.data?.find((room) => room.roomId === booking.roomId)?.roomName}</strong>
                  <div>{formatBookingTime(booking)}</div>
                </div>
                <a href={`#/bookings/${booking.bookingId}/edit`}>Edit</a>
              </div>
            </li>
          ))}
        </ul>
      )}
    </>
  )
}
