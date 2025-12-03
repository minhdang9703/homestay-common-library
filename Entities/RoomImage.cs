using Homestay.Common.SeedWork;

namespace Homestay.Common.Entities
{
    public class RoomImage : BaseEntity
    {
        public int RoomId { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public int DisplayOrder { get; set; }
        public DateTime CreatedAt { get; set; }

        public RoomImage() { }

        public RoomImage(int roomId, string imageUrl, int displayOrder = 0)
        {
            RoomId = roomId;
            ImageUrl = imageUrl;
            DisplayOrder = displayOrder;
            CreatedAt = DateTime.UtcNow;
        }
    }
}
