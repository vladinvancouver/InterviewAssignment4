import { useState, type FormEvent } from 'react'
import { sendBookingRequest } from './sendBookingRequest'
import type { Booking, Room } from './types'
import { useApi } from './useApi'

const durationOptions = [
  { minutes: 15, label: '15 min' },
  { minutes: 30, label: '30 min' },
  { minutes: 45, label: '45 min' },
  { minutes: 60, label: '1 hour' },
  { minutes: 90, label: '1 hour 30 min' },
  { minutes: 120, label: '2 hours' },
  { minutes: 150, label: '2 hours 30 min' },
  { minutes: 180, label: '3 hours' },
  { minutes: 240, label: '4 hours' },
  { minutes: 300, label: '5 hours' },
  { minutes: 480, label: '8 hours' },
  { minutes: 600, label: '10 hours' },
  { minutes: 720, label: '12 hours' },
]

// Pass bookingId to edit a booking, or roomId to add one for that room.
type Props = { bookingId: number; roomId?: never } | { roomId: number; bookingId?: never }

export default function BookingForm({ bookingId, roomId }: Props) {
  const isEdit = bookingId !== undefined
  const rooms = useApi<Room[]>('/api/v2/rooms/GetAll')
  const myBookings = useApi<Booking[]>(isEdit ? '/api/v2/bookings/GetMine' : null)
  const booking = myBookings.data?.find((item) => item.bookingId === bookingId)

  const title = isEdit ? 'Edit booking' : 'Book a room'

  if (rooms.hasFailed || myBookings.hasFailed) {
    return <p role="alert">Could not load this screen.</p>
  }
  if (!rooms.data || (isEdit && !myBookings.data)) {
    return <p>Loading...</p>
  }
  if (isEdit && !booking) {
    return (
      <>
        <p>That booking was not found.</p>
        <a href="#/bookings">Back to my bookings</a>
      </>
    )
  }

  return (
    <>
      <h2>{title}</h2>
      <Fields rooms={rooms.data} booking={booking} initialRoomId={booking?.roomId ?? roomId!} />
    </>
  )
}

// Formats a date for a datetime-local input, which expects local time.
function toInputValue(date: Date) {
  const local = new Date(date.getTime() - date.getTimezoneOffset() * 60_000)
  return local.toISOString().slice(0, 16)
}

type FieldsProps = {
  rooms: Room[]
  booking?: Booking
  initialRoomId: number
}

function Fields({ rooms, booking, initialRoomId }: FieldsProps) {
  const originalStart = booking ? toInputValue(new Date(booking.startTime)) : ''
  const originalMinutes = booking
    ? (new Date(booking.endTime).getTime() - new Date(booking.startTime).getTime()) / 60_000
    : 60

  // Keeps a duration that is not in the list, so that saving does not silently change it.
  const options = durationOptions.some((option) => option.minutes === originalMinutes)
    ? durationOptions
    : [...durationOptions, { minutes: originalMinutes, label: `${originalMinutes} min` }]

  const [selectedRoomId, setSelectedRoomId] = useState(initialRoomId)
  const [start, setStart] = useState(originalStart)
  const [durationMinutes, setDurationMinutes] = useState(originalMinutes)
  const [error, setError] = useState('')
  const [isSubmitting, setIsSubmitting] = useState(false)

  async function save(event: FormEvent) {
    event.preventDefault()
    setError('')
    setIsSubmitting(true)

    // An untouched start time is sent back exactly as it was received.
    const startDate = booking && start === originalStart ? new Date(booking.startTime) : new Date(start)
    const endDate = new Date(startDate.getTime() + durationMinutes * 60_000)

    const failure = await sendBookingRequest(
      booking ? `/api/v2/bookings/Update/${booking.bookingId}` : '/api/v2/bookings/Add',
      {
        method: booking ? 'PUT' : 'POST',
        headers: { 'Content-Type': 'application/json' },
        // The start input holds local time; the API receives UTC.
        body: JSON.stringify({
          roomId: selectedRoomId,
          startTime: startDate.toISOString(),
          endTime: endDate.toISOString(),
        }),
      },
      'Could not save the booking. Please try again.',
    )
    setError(failure)
    setIsSubmitting(false)
  }

  return (
    <form className="booking-form" onSubmit={save}>
      <label>
        Room
        <select value={selectedRoomId} onChange={(event) => setSelectedRoomId(Number(event.target.value))}>
          {rooms.map((room) => (
            <option key={room.roomId} value={room.roomId}>
              {room.roomName}
            </option>
          ))}
        </select>
      </label>
      <label>
        Start
        <input type="datetime-local" value={start} onChange={(event) => setStart(event.target.value)} required />
      </label>
      <label>
        Duration
        <select value={durationMinutes} onChange={(event) => setDurationMinutes(Number(event.target.value))}>
          {options.map((option) => (
            <option key={option.minutes} value={option.minutes}>
              {option.label}
            </option>
          ))}
        </select>
      </label>
      {error && <p role="alert">{error}</p>}
      <div className="form-actions">
        <button type="submit" disabled={isSubmitting}>
          {booking ? 'Save' : 'Book room'}
        </button>
        {booking && (
          <button type="button" onClick={() => (window.location.hash = `#/bookings/${booking.bookingId}/delete`)}>
            Delete...
          </button>
        )}
        <a href={booking ? '#/bookings' : '#/rooms'}>Cancel</a>
      </div>
    </form>
  )
}
