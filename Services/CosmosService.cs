using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Configuration;
using BlazorCosmosApp.Models;

namespace BlazorCosmosApp.Services
{
    public class CosmosService
    {
        private readonly Container _container;

        public CosmosService(IConfiguration configuration)
        {
            var cosmosConfig = configuration.GetSection("CosmosDb");
            var client = new CosmosClient(cosmosConfig["Account"], cosmosConfig["Key"]);
            var database = client.GetDatabase(cosmosConfig["DatabaseName"]);
            _container = database.GetContainer(cosmosConfig["ContainerName"]);
        }

        // INSERT
        public async Task AddMessageAsync(SupportMessage message)
        {
            await _container.CreateItemAsync(message, new PartitionKey(message.Category));
        }

        // READ ALL
        public async Task<List<SupportMessage>> GetAllMessagesAsync()
        {
            var query = _container.GetItemQueryIterator<SupportMessage>();
            var results = new List<SupportMessage>();
            while (query.HasMoreResults)
            {
                var response = await query.ReadNextAsync();
                results.AddRange(response);
            }
            return results;
        }
    }
}