// Sends a change to the bookings API and returns to My bookings when it works.
// Returns the message to show when it does not, otherwise an empty string.
export async function sendBookingRequest(url: string, init: RequestInit, failureMessage: string): Promise<string> {
  try {
    const response = await fetch(url, init)
    if (response.ok) {
      window.location.hash = '#/bookings'
      return ''
    }
    if (response.status === 401) {
      return 'Your session has ended. Refresh the page and sign in again.'
    }
    if (response.status === 404) {
      return 'That booking no longer exists.'
    }
    if (response.status === 400 || response.status === 409) {
      const body = await response.json()
      return body.message ?? 'Please check the start time and duration.'
    }
    return failureMessage
  } catch {
    return failureMessage
  }
}
