using Homestay.Common.SeedWork;

namespace Homestay.Common.Entities
{
    public class Room : BaseEntity, IAggregateRoot
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Capacity { get; set; }
        public string Location { get; set; } = string.Empty;
        public string Status { get; set; } = "available";
        public int AdminId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        private readonly List<RoomImage> _images = new();
        public IReadOnlyList<RoomImage> Images => _images.AsReadOnly();

        public Room() { }

        public Room(string name, string description, decimal price, int capacity, string location, int adminId)
        {
            Name = name;
            Description = description;
            Price = price;
            Capacity = capacity;
            Location = location;
            AdminId = adminId;
            Status = "available";
            CreatedAt = DateTime.UtcNow;
        }

        public void AddImage(RoomImage image)
        {
            if (image == null)
                throw new ArgumentNullException(nameof(image));

            _images.Add(image);
        }

        public void RemoveImage(int imageId)
        {
            var image = _images.FirstOrDefault(x => x.Id == imageId);
            if (image != null)
                _images.Remove(image);
        }

        public void ClearImages()
        {
            _images.Clear();
        }

        public void UpdateInfo(string name, string description, decimal price, int capacity, string location)
        {
            Name = name;
            Description = description;
            Price = price;
            Capacity = capacity;
            Location = location;
            UpdatedAt = DateTime.UtcNow;
        }

        public void SetStatus(string status)
        {
            if (!IsValidStatus(status))
                throw new ArgumentException($"Invalid room status: {status}");

            Status = status;
            UpdatedAt = DateTime.UtcNow;
        }

        private bool IsValidStatus(string status)
        {
            return status is "available" or "maintenance" or "unavailable";
        }
    }
}
