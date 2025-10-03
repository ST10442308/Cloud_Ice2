using Azure;
using Azure.Data.Tables;
using IceTask2_AzureTableStorage.Models;

namespace IceTask2_AzureTableStorage.Services
{
    public class TableStorageService
    {
        public readonly TableClient _productTableClient; // for product table
        public TableStorageService(string connectionString)
        {
            _productTableClient = new TableClient(connectionString, "Product");
        }
        public async Task<List<Product>> GetAllProductsAsync()
        {
            var products = new List<Product>();
            await foreach (var product in _productTableClient.QueryAsync<Product>())
            {
                products.Add(product);
            }
            return products;
        }

        public async Task AddProductAsync(Product product)
        {
            if (string.IsNullOrEmpty(product.PartitionKey) || string.IsNullOrEmpty(product.RowKey))
            {
                throw new ArgumentException("PartitionKey and RowKey must be set");
            }
            try
            {
                await _productTableClient.AddEntityAsync(product);
            }
            catch (RequestFailedException ex)
            {
                throw new InvalidOperationException("Error adding entity to Table storage", ex);
            }
        }

        public async Task DeleteProductAsync(string partitionKey, string rowKey)
        {
            await _productTableClient.DeleteEntityAsync(partitionKey, rowKey);

        }
    }
}
