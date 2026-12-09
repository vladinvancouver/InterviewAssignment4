using System;

namespace InterviewAssignment4.Common.Exceptions
{
    public class BookingConflictException : Exception
    {
        public BookingConflictException()
        {
        }

        public BookingConflictException(string message) : base(message)
        {
        }

        public BookingConflictException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
