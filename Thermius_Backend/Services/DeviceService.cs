
using Thermius_Backend.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace Thermius_Backend.Services
{
    public class DeviceService
    {
        private readonly IMongoCollection<Device> _devices;

        public DeviceService(IOptions<ThermiusDatabaseSettings> settings)
        {
            var client = new MongoClient(settings.Value.ConnectionString);
            var database = client.GetDatabase(settings.Value.DatabaseName);
            _devices = database.GetCollection<Device>(settings.Value.DeviceCollectionName);
        }

        public List<Device> Get() => _devices.Find(device => true).ToList();
        public Device Get(string id) => _devices.Find(device => device.Id == id).FirstOrDefault();
        public void Create(Device device) => _devices.InsertOne(device);
        public void Update(string id, Device device) => _devices.ReplaceOne(d => d.Id == id, device);
        public void Remove(string id) => _devices.DeleteOne(d => d.Id == id);
    }
}
