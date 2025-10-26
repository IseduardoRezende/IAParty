using MongoDB.Driver;

namespace IAParty.Domain.Settings
{
    public class MongoConnection
    {
        public MongoConnection()
        {
            Database = string.Empty;
            Connection = string.Empty;
        }

        public string Connection { get; set; }

        public string Database { get; set; }
    
        public IMongoCollection<T> Connect<T>(in string collection)
        {
            ArgumentNullException.ThrowIfNull(collection);

            var client = new MongoClient(Connection);
            var db = client.GetDatabase(Database);
            return db.GetCollection<T>(collection);
        }
    }
}
