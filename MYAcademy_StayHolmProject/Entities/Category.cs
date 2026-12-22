using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace MYAcademy_StayHolmProject.Entities
{
    public class Category
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string CategoryIcon { get; set; }
        public bool IsActive { get; set; }
    }
}
