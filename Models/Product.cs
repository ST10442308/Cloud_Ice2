using Azure;
using Azure.Data.Tables;
namespace IceTask2_AzureTableStorage.Models
{
    public class Product : ITableEntity
    {
        //public string RowKey { get; set; }

        //public string PartitionKey { get; set; }


        public string PartitionKey { get; set; } = "Products";
        public string RowKey { get; set; } = Guid.NewGuid().ToString();
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }

        public required string Name { get; set; } = string.Empty;

        public required int Quantity { get; set; } 

        public required decimal Price { get; set; }

        public required bool Clearance { get; set; }

        //public ETag ETag { get; set; }

        //public DateTimeOffset? Timestamp { get; set; }
    }
}
