namespace Homestay.Common.ValueObjects
{
    public class DateRange
    {
        public DateTime StartDate { get; }
        public DateTime EndDate { get; }

        public DateRange(DateTime startDate, DateTime endDate)
        {
            if (startDate >= endDate)
                throw new ArgumentException("Start date must be before end date");

            StartDate = startDate.Date;
            EndDate = endDate.Date;
        }

        public int GetNumberOfDays()
        {
            return (EndDate - StartDate).Days;
        }

        public bool OverlapsWith(DateRange other)
        {
            return StartDate < other.EndDate && EndDate > other.StartDate;
        }

        public bool Contains(DateTime date)
        {
            return date.Date >= StartDate && date.Date <= EndDate;
        }

        public override bool Equals(object? obj)
        {
            if (obj is not DateRange other)
                return false;

            return StartDate == other.StartDate && EndDate == other.EndDate;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(StartDate, EndDate);
        }

        public static bool operator ==(DateRange? a, DateRange? b)
        {
            if (a is null && b is null)
                return true;

            if (a is null || b is null)
                return false;

            return a.Equals(b);
        }

        public static bool operator !=(DateRange? a, DateRange? b)
        {
            return !(a == b);
        }
    }
}
