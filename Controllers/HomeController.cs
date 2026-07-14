using Microsoft.AspNetCore.Mvc;
using TempDataModelEx.Models;
namespace TempDataModelEx.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            TempData["BookID"] = 123;
            TempData["BookName"] = "Complete Ref C++";
            TempData["AuthorName"] = "Scott Allen";
            TempData["Price"] = 450;
            //return View();
            return RedirectToAction("ViewTempData");
        }
        public IActionResult ViewTempData()
        {
            return View();
        }

        public IActionResult GetModel()
        {
            Product p = new Product();
            return View(p);
        }

        public IActionResult DisplayEmps()
        {
            var res = Emp.GetEmps();
            return View(res);
        }
    }
}
