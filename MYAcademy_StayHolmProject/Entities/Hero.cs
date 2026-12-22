using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace MYAcademy_StayHolmProject.Entities
{
    public class Hero
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string HeroId { get; set; }
        public string HeroTitle { get; set; }
        public string HeroDescription { get; set; }
        public string HeroBackgroundImageUrl { get; set; }
        public bool IsActive { get; set; }
        public string? HeroFeaturedHouseId { get; set; }
    }
}