using MongoDB.Driver;
using ProductCatalogService.Models;

namespace ProductCatalogService.Services
{
    public class ProductService
    {
        //Connection method to mongoDb
        private readonly IMongoCollection<Product> _products;

        public ProductService(IConfiguration config)
        {
            var settings = config.GetSection("MongoDB").Get<MongoDBSettings>();
            var client = new MongoClient(settings.ConnectionString);
            var database = client.GetDatabase(settings.DatabaseName);
            _products = database.GetCollection<Product>(settings.CollectionName);
        }

        //Gets all the Products
        public List<Product> Get() => _products.Find(p => true).ToList();

        //Gets only one Product
        public Product Get(string id) => _products.Find(p => p.Id == id).FirstOrDefault();

        //Creates one Product
        public Product Create(Product product)
        {
            _products.InsertOne(product);
            return product;
        }
        
        //Deletes one product
        public Product Delete(string id) => _products.FindOneAndDelete(p => p.Id == id);

        //Update Product by id
        public void Update(string id, Product updatedProduct)
        {
            _products.ReplaceOne(p => p.Id == id, updatedProduct);
        }
    }

}
