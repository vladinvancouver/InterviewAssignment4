import type { Booking } from './types'

const dateTimeFormat = new Intl.DateTimeFormat(undefined, { dateStyle: 'medium', timeStyle: 'short' })

export function formatBookingTime(booking: Booking) {
  return dateTimeFormat.formatRange(new Date(booking.startTime), new Date(booking.endTime))
}
