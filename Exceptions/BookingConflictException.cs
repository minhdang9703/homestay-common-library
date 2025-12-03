namespace Homestay.Common.Exceptions
{
    public class BookingConflictException : CoreException
    {
        public BookingConflictException(string message = "The room is already booked for the selected dates")
            : base(message)
        {
        }
    }
}
