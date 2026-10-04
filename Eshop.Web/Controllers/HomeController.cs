using System.Diagnostics;
using Eshop.Datalayer.Context;
using Eshop.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace Eshop.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly EshopContext _context;

        public HomeController(EshopContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var products=_context.Products.OrderByDescending(p=>p.RegisterDate).Take(6);
            return View(products);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
