using Microsoft.AspNetCore.Mvc;

namespace Test_MVC.Controllers
{
    public class ButtonController : Controller
    {
        [ActionName("Index")] // Views/button/index.cshtml
        public IActionResult Index(string message)
        {
            ViewBag.Message = message;
            return View();
        }

        [HttpPost]
        public IActionResult ButtonClick()
        {
            return RedirectToAction("Index", new { message = "Nút đã click!" });
        }
        //"https://Button/testjavascript"
        
        public IActionResult IndexWithJavaScript()
        {
            return View();
        }

        public IActionResult GetMessagePartial()
        {
            var message = $"Nút đã được click lúc: {DateTime.Now:HH:mm:ss}";
            return PartialView("_MessagePartial", message);
        }
    }
}
