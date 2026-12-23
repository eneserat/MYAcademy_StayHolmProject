using AspNetCore.Identity.Mongo.Model;
using Microsoft.AspNetCore.Identity;
using MongoDB.Bson.Serialization.Attributes;

namespace MYAcademy_StayHolmProject.Entities
{
    public class AppUser:MongoUser<string>
    {
       
        public string Name { get; set; }
        public string Surname { get; set; }
        public string? Country { get; set; }
        public string? City { get; set; }
        public string? ProfileImageUrl { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsActive { get; set; }
     

    }
}
