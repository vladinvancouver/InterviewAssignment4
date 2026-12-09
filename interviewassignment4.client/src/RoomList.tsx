import { formatBookingTime } from './format'
import type { Booking, Room, User } from './types'
import { useApi } from './useApi'

export default function RoomList({ user }: { user: User | null }) {
  const rooms = useApi<Room[]>('/api/v2/rooms/GetAll')
  const bookings = useApi<Booking[]>(user ? '/api/v2/bookings/GetUpcoming' : null)

  return (
    <>
      <div className="screen-heading">
        <h2>Rooms</h2>
        {user && <a href="#/bookings">My bookings</a>}
      </div>

      {!user && <p>Sign in to see bookings and book a room.</p>}
      {!rooms.data && !rooms.hasFailed && <p>Loading rooms...</p>}
      {rooms.hasFailed && <p role="alert">Could not load rooms.</p>}
      {user && bookings.hasFailed && <p role="alert">Could not load bookings.</p>}
      {rooms.data?.length === 0 && <p>No rooms found.</p>}

      <ul className="rooms">
        {rooms.data?.map((room) => (
          <li key={room.roomId}>
            <div className="room-heading">
              <strong>{room.roomName}</strong>
              {user && <a href={`#/rooms/${room.roomId}/book`}>Book</a>}
            </div>

            {user && (
              <ul>
                {bookings.data
                  ?.filter((booking) => booking.roomId === room.roomId)
                  .map((booking) => (
                    <li key={booking.bookingId}>
                      {formatBookingTime(booking)}
                      {' - '}
                      {booking.userDisplayName}
                    </li>
                  ))}
              </ul>
            )}
          </li>
        ))}
      </ul>
    </>
  )
}
