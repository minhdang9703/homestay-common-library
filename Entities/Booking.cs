using Homestay.Common.SeedWork;

namespace Homestay.Common.Entities
{
    public class Booking : BaseEntity, IAggregateRoot
    {
        public int UserId { get; set; }
        public int RoomId { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public decimal TotalPrice { get; set; }
        public string Status { get; set; } = "pending";
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? CancelledAt { get; set; }

        public Booking() { }

        public Booking(int userId, int roomId, DateTime checkInDate, DateTime checkOutDate, decimal totalPrice)
        {
            UserId = userId;
            RoomId = roomId;
            CheckInDate = checkInDate;
            CheckOutDate = checkOutDate;
            TotalPrice = totalPrice;
            Status = "pending";
            CreatedAt = DateTime.UtcNow;
        }

        public void Confirm()
        {
            if (Status != "pending")
                throw new InvalidOperationException("Only pending bookings can be confirmed");

            Status = "confirmed";
            UpdatedAt = DateTime.UtcNow;
        }

        public void Cancel()
        {
            if (Status == "cancelled")
                throw new InvalidOperationException("Booking is already cancelled");

            if (Status == "completed")
                throw new InvalidOperationException("Completed bookings cannot be cancelled");

            Status = "cancelled";
            CancelledAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Complete()
        {
            if (Status != "confirmed")
                throw new InvalidOperationException("Only confirmed bookings can be completed");

            Status = "completed";
            UpdatedAt = DateTime.UtcNow;
        }

        public int GetNumberOfNights()
        {
            return (CheckOutDate.Date - CheckInDate.Date).Days;
        }

        public bool OverlapsWith(DateTime checkInDate, DateTime checkOutDate)
        {
            return CheckInDate < checkOutDate && CheckOutDate > checkInDate;
        }

        public bool IsActive()
        {
            return Status is "pending" or "confirmed";
        }
    }
}
