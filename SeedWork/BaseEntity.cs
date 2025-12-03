namespace Homestay.Common.SeedWork
{
    public abstract class BaseEntity
    {
        public int Id { get; set; }

        public override bool Equals(object? obj)
        {
            if (obj is not BaseEntity entity)
                return false;

            return Id == entity.Id && GetType() == obj.GetType();
        }

        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }

        public static bool operator ==(BaseEntity? a, BaseEntity? b)
        {
            if (a is null && b is null)
                return true;

            if (a is null || b is null)
                return false;

            return a.Equals(b);
        }

        public static bool operator !=(BaseEntity? a, BaseEntity? b)
        {
            return !(a == b);
        }
    }
}

