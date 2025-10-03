using IceTask2_AzureTableStorage.Models;
using IceTask2_AzureTableStorage.Services;
using Microsoft.AspNetCore.Mvc;

namespace IceTask2_AzureTableStorage.Controllers
{
    public class ProductController : Controller
    {
        private readonly TableStorageService _tableStorageService;
        // public readonly TableClient _productTableClient; // for product table

        public ProductController(TableStorageService tableStorageService)
        {
            _tableStorageService = tableStorageService;
            // _productTableClient =new  productTableClient;

        }

        public async Task<IActionResult> Index()
        {
            var products = await _tableStorageService.GetAllProductsAsync();
            return View(products);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Product product)
        {
            if (ModelState.IsValid)
            {
                product.PartitionKey = "ProductPartition";
                product.RowKey = Guid.NewGuid().ToString();
                await _tableStorageService.AddProductAsync(product);
                return RedirectToAction("Index");
            }
            // await _productTableClient.AddEntityAsync(product);
            return View(product);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteProduct(string partitionKey, string rowKey, Product product)
        {
            if (product != null)
            //delete table entity
            await _tableStorageService.DeleteProductAsync(partitionKey, rowKey);
            return RedirectToAction("Index");
        }

        public IActionResult Create()
        {
            return View();
        }
    }
}
