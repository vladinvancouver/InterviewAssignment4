using System;

namespace InterviewAssignment4.DataTransfer.Objects
{
    public class CreateBookingRequest
    {
        public int RoomId { get; set; }
        public DateTimeOffset StartTime { get; set; }
        public DateTimeOffset EndTime { get; set; }
    }
}
