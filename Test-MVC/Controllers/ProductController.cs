using Microsoft.AspNetCore.Mvc;
using Test_MVC.Services;

namespace Test_MVC.Controllers
{
    public class ProductController : Controller
    {
        private readonly ProductApiClient _productApiClient;

        public ProductController(ProductApiClient productApiClient)
        {
            _productApiClient = productApiClient;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _productApiClient.GetAllAsync();
            return View(products);
        }

        public async Task<IActionResult> Detail(int id)
        {
            var product = await _productApiClient.GetByIdAsync(id);

            if (product is null)
                return NotFound();

            return View(product);
        }
    }
}
