export type User = {
  userId: number
  userName: string
  displayName: string
}

export type Room = {
  roomId: number
  roomName: string
}

export type Booking = {
  bookingId: number
  roomId: number
  userId: number
  userDisplayName: string
  startTime: string
  endTime: string
}
