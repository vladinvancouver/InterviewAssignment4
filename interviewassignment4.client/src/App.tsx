import { useEffect, useState } from 'react'
import Banner from './Banner'
import BookingForm from './BookingForm'
import DeleteBooking from './DeleteBooking'
import MyBookings from './MyBookings'
import RoomList from './RoomList'
import type { User } from './types'
import { useHash } from './useHash'

export default function App() {
  const [user, setUser] = useState<User | null | undefined>(undefined)
  const hash = useHash()

  useEffect(() => {
    async function loadCurrentUser() {
      try {
        const response = await fetch('/api/v2/account/Current')
        setUser(response.status === 200 ? await response.json() : null)
      } catch {
        // Treat an unreachable server as signed out.
        setUser(null)
      }
    }

    loadCurrentUser()
  }, [])

  function renderScreen() {
    if (user === undefined) {
      return null
    }
    if (user === null) {
      return <RoomList user={null} />
    }

    const addMatch = hash.match(/^#\/rooms\/(\d+)\/book$/)
    if (addMatch) {
      return <BookingForm key={hash} roomId={Number(addMatch[1])} />
    }

    const editMatch = hash.match(/^#\/bookings\/(\d+)\/edit$/)
    if (editMatch) {
      return <BookingForm key={hash} bookingId={Number(editMatch[1])} />
    }

    const deleteMatch = hash.match(/^#\/bookings\/(\d+)\/delete$/)
    if (deleteMatch) {
      return <DeleteBooking key={hash} bookingId={Number(deleteMatch[1])} />
    }

    if (hash === '#/rooms') {
      return <RoomList user={user} />
    }

    return <MyBookings key={user.userId} />
  }

  return (
    <>
      <Banner
        user={user}
        onSignedIn={(signedInUser) => {
          setUser(signedInUser)
          window.location.hash = '#/bookings'
        }}
        onSignedOut={() => {
          setUser(null)
          window.location.hash = ''
        }}
      />
      <main>{renderScreen()}</main>
    </>
  )
}
