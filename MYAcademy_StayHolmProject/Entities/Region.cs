using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MYAcademy_StayHolmProject.Entities
{
    public class Region
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string RegionId { get; set; }
        public string RegionName { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public List<string>Cities { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsFeatured { get; set; }
        public bool IsActive { get; set; }
    }
}
