using Esho.Datalayer.Context;
using Eshop.Datalayer.Migrations;
using Eshop.Datalayer.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Eshop.Web.Areas.Admin.Contorllers
{
    [Area("Admin")]
    public class ProductGalleriesController : Controller
    {
        private readonly EshopContext _context;

        public ProductGalleriesController(EshopContext context)
        {
            _context = context;
        }

        // GET: Admin/ProductGalleries
        public async Task<IActionResult> Index(int id)
        {
            ViewData["id"] = id;
            var eshopContext = _context.ProductGalleries
                .Where(p=>p.ProductId==id);
            return View(await eshopContext.ToListAsync());
        }

        // GET: Admin/ProductGalleries/Create
        public IActionResult Create(int id)
        {
            ViewData["id"] = id;
            return View();
        }

        // POST: Admin/ProductGalleries/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("GalleryId,ProductId,Title,ImageName")] ProductGallery productGallery,
            IFormFile imgUp)
        {
            if (ModelState.IsValid)
            {
                if (imgUp == null)
                {
                    return View();
                }
                else
                {
                    string ex = Path.GetExtension(imgUp.FileName);
                    productGallery.ImageName = Guid.NewGuid().ToString() + ex;
                    string savePath = Path
                   .Combine(Directory.GetCurrentDirectory(), "wwwroot/photo", productGallery.ImageName);
                    using (var stream = new FileStream(savePath, FileMode.Create))
                    {
                        imgUp.CopyTo(stream);
                    }
                }
                _context.Add(productGallery);
                await _context.SaveChangesAsync();
                return Redirect("/Admin/ProductGalleries/Index/" + productGallery.ProductId);
            }
            return View(productGallery);
        }

        // GET: Admin/ProductGalleries/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var productGallery = await _context.ProductGalleries
                .Include(p => p.Product)
                .FirstOrDefaultAsync(m => m.GalleryId == id);
            if (productGallery == null)
            {
                return NotFound();
            }

            return View(productGallery);
        }

        // POST: Admin/ProductGalleries/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var productGallery = await _context.ProductGalleries.FindAsync(id);
            if (productGallery != null)
            {
                _context.ProductGalleries.Remove(productGallery);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ProductGalleryExists(int id)
        {
            return _context.ProductGalleries.Any(e => e.GalleryId == id);
        }
    }
}
