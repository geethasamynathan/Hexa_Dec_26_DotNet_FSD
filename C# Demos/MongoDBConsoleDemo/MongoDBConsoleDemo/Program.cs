using MongoDB.Bson;
using MongoDB.Driver;
using System.Security.Cryptography;

namespace MongoDBConsoleDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string connectionString = "mongodb://localhost:27017/?serverSelectionTimeoutMS=5000";

            using var client = new MongoClient(connectionString);

            IMongoDatabase database = client.GetDatabase("medisupply");

            IMongoCollection<BsonDocument> collection = database.GetCollection<BsonDocument>("products");

            database.RunCommand<BsonDocument>(new BsonDocument("ping", 1));

            Console.WriteLine("Connected successfully");

            long count = collection.CountDocuments(new BsonDocument());

            Console.WriteLine($"Total  products {count}");

            //BsonDocument product = new BsonDocument
            //{
            //      { "productId","M109"},
            //      { "name", "Oxygen Concentrator"},
            //      {"category", "Diagnostics"},
            //      { "brand", 25000 },
            //      { "price", 350},
            //      { "stock", 4},
            //      { "active", true}
            //    };

            //collection.InsertOne(product);
            //Console.WriteLine("Product inserted successfully!..");

            //var filter = Builders<BsonDocument>.Filter.Empty;
            //var products = collection.Find(filter).ToList();

            //foreach (var product in products)
            //{
            //    Console.WriteLine(product.ToJson());
            //}

            //// update the brand
            //var filter = Builders<BsonDocument>.Filter.Eq("productId", "M109");
            //var update = Builders<BsonDocument>.Update.Set("brand", "Aircare");
            //var result = collection.UpdateOne(filter, update);

            //Console.WriteLine("Matched : "+result.MatchedCount);
            //Console.WriteLine("Modified : "+result.ModifiedCount);


            //// update the stock
            //var filter = Builders<BsonDocument>.Filter.Eq("productId", "M109");
            //var update = Builders<BsonDocument>.Update.Inc("stock", 5);
            //collection.UpdateOne(filter, update);


            //// delete the product
            //var filter = Builders<BsonDocument>.Filter.Eq("productId", "M109");
            //var result = collection.DeleteOne(filter);
            //Console.WriteLine("Deleted : "+result.DeletedCount);


            //// search products by category
            //var filter = Builders<BsonDocument>.Filter.Eq("category", "Diagnostics");
            //var products = collection.Find(filter).ToList();
            //foreach (var product in products)
            //{
            //    Console.WriteLine(product.ToJson());
            //}


            // search products based on Price Range
            var builder = Builders<BsonDocument>.Filter;
            var minimumPrice = builder.Gte("price", 1000);

            var maximumPrice = builder.Lte("price", 3000);
            var filter = builder.And(minimumPrice, maximumPrice);
            var products = collection.Find(filter).ToList();
            foreach (var product in products)
            {
                Console.WriteLine(product.ToJson());
            }
            Console.ReadLine();
        }
    }
}
