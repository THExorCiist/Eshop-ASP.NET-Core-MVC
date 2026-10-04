using Eshop.Datalayer.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Eshop.Web.Controllers
{
    public class ProductController : Controller
    {
        private readonly EshopContext _context;

        public ProductController(EshopContext context)
        {
            _context = context;
        }
        public ActionResult Index(string search)
        {
            var res = _context.Products.
                Where(p => p.Title.Contains(search) ||
                p.ShortDescription.Contains(search) ||
                p.Description.Contains(search) ||
                (p.Tags!=null && p.Tags.Contains(search)));
            ViewData["Search"] = search;
            return View(res);
        }

        [Route("Groups/{id}/{title}")]
        public IActionResult ShowProductByGroup(int id, string title)
        {
            var product = _context.Products.
                Where(p => p.GroupId == id)
                .ToList();

            ViewData["Title"] = title;
            return View(product);
        }

        public IActionResult ShowProduct(int id)
        {
            var product = _context.Products.Include(p => p.ProductGalleries)
                           .FirstOrDefault(p => p.ProductId == id);
            if (product == null)
            {
                return NotFound();
            }
            product.Visit++;
            _context.SaveChanges();
            return View(product);
        }
    }
}
