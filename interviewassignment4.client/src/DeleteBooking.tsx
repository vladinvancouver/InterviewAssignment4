import { useState } from 'react'
import { formatBookingTime } from './format'
import { sendBookingRequest } from './sendBookingRequest'
import type { Booking, Room } from './types'
import { useApi } from './useApi'

export default function DeleteBooking({ bookingId }: { bookingId: number }) {
  const bookings = useApi<Booking[]>('/api/v2/bookings/GetMine')
  const rooms = useApi<Room[]>('/api/v2/rooms/GetAll')
  const [error, setError] = useState('')
  const [isSubmitting, setIsSubmitting] = useState(false)

  if (bookings.hasFailed || rooms.hasFailed) {
    return <p role="alert">Could not load this screen.</p>
  }
  if (!bookings.data || !rooms.data) {
    return <p>Loading...</p>
  }

  const booking = bookings.data.find((item) => item.bookingId === bookingId)
  if (!booking) {
    return (
      <>
        <p>That booking was not found.</p>
        <a href="#/bookings">Back to my bookings</a>
      </>
    )
  }

  async function deleteBooking() {
    setError('')
    setIsSubmitting(true)
    const failure = await sendBookingRequest(
      `/api/v2/bookings/Delete/${bookingId}`,
      { method: 'DELETE' },
      'Could not delete the booking. Please try again.',
    )
    setError(failure)
    setIsSubmitting(false)
  }

  return (
    <>
      <h2>Delete booking</h2>
      <p>Are you sure you want to delete this booking?</p>
      <p>
        <strong>{rooms.data.find((room) => room.roomId === booking.roomId)?.roomName}</strong>
        <br />
        {formatBookingTime(booking)}
      </p>
      {error && <p role="alert">{error}</p>}
      <div className="form-actions">
        <button type="button" disabled={isSubmitting} onClick={deleteBooking}>
          Delete
        </button>
        <a href={`#/bookings/${bookingId}/edit`}>Cancel</a>
      </div>
    </>
  )
}
