using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using Test_MVC.Models;
using Test_MVC.ViewModel;

namespace Test_MVC.Controllers
{
    public class FormController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult TagHelper()
        {
            return View();
        }

        [ActionName("Login")]


        public IActionResult Login(UserLoginVm userLoginVm)
        {

            if (!ModelState.IsValid)
            {
                return View();
            }
            return  RedirectToAction("Success");
        }

        public IActionResult Success()
        {
            return View();
        }


    }
}
