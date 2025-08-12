using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace ProductCatalogService.Models
{
    public class Product
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        [BsonElement("name")]
        public string Name { get; set; } = null!;

        [BsonElement("price")]
        public decimal Price { get; set; }

        [BsonElement("expiryDate")]
        public string ExpiryDate { get; set; } = null!;
    }
}
