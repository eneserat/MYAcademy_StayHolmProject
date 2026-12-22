using MongoDB.Bson.Serialization.Attributes;

namespace MYAcademy_StayHolmProject.Entities
{
    public class Review
    {
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ReviewId { get; set; }

        public string HouseId { get; set; }
        public string AppUserId { get; set; }
        public string ReservationId { get; set; }
        public string Comment { get; set; }
        public int Rating { get; set; }
        public DateTime CreatedDate { get; set; }
        public string Status { get; set; }

    }
}
