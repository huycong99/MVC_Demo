using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Test_MVC.Models;
using Test_MVC.ViewModel;

namespace Test_MVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        [ActionName("hola")]
        public string HelloWord()
        {
            //giup nguyên tên method nhưng khi gọi action thì dùng tên khác
            return "xin chào mọi người";
        }

        [NonAction]
        public Product GetProduct(int id)
        {
            // muốn method là public nhưng ko phải action method và dùng ở những chỗ khác
            return new Product
            {
                Id = id,
                Name = "Non Action Product",
                Price = 9.99M,
                Description = "This product is from a non-action method."
            };
        }
        //"https://localhost:xxxx/Home/index"
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult ControlSyntax()
        {
            return View();
        }
        //GET https://Home/modeltest -> vào thư mục Views để tìm view, vào folder Home, chọn view có tên là moddeltest
        [HttpGet]
        public IActionResult ModelTest()
        {
            // best practice
            var product = new Product
            {
                Id = 1,
                Name = "Sample Product",
                Price = 19.99M,
                Description = "This is a sample product for testing."
            };

            //var order = new Order();

            return View(product/*,order*/);
        }
        // https://localhost:xxxx/Home/ModelTestNoView -> vào folder Views/Home/chọn modeltestnoview
        public IActionResult ModelTestNoView()
        {
            // best practice
            var product = new Product
            {
                Id = 1,
                Name = "Sample Product",
                Price = 19.99M,
                Description = "This is a sample product for testing."
            };

            return View(product);
        }

        public IActionResult ViewModelTest()
        {
            // best practice
            Product product = new Product
            {
                Id = 2,
                Name = "ViewModel Product",
                Price = 29.99M,
                Description = "This product is used in a ViewModel test."
            };

            Order order = new Order
            {
                OrderId = 1001,
                OrderNumber = "ORD-1001",
                OrderDate = DateTime.Now
            };

            ProductOrderVm productOrderVm = new ProductOrderVm
            {
                Product = product,
                Order = order
            };

            return View(productOrderVm);
        }

        public IActionResult ViewBagTest()
        {
            // không checking complie time -> ko an toàn
            ViewBag.Product = new Product
            {
                Id = 3,
                Name = "ViewBag Product",
                Price = 39.99M,
                Description = "This product is used in a ViewBag test."
            };

            ViewBag.Order = new Order
            {
                OrderId = 1002,
                OrderNumber = "ORD-1002",
                OrderDate = DateTime.Now
            };

            return View();
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
