using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Eshop.Datalayer.Models;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Security.Cryptography;
using Eshop.Datalayer.Context;

namespace Eshop.Web.Areas.Admin.Contorllers
{
    [Area("Admin")]
    public class ProductsController : Controller
    {
        private readonly EshopContext _context;

        public ProductsController(EshopContext context)
        {
            _context = context;
        }

        // GET: Admin/Products
        public async Task<IActionResult> Index()
        {
            var eshopContext = _context.Products.Include(p => p.ProductGroup);
            return View(await eshopContext.ToListAsync());
        }

        // GET: Admin/Products/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.ProductGroup)
                .FirstOrDefaultAsync(m => m.ProductId == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // GET: Admin/Products/Create
        public IActionResult Create()
        {
            ViewData["GroupId"] = new SelectList(_context.ProductGroups, "GroupId", "GroupTitle");
            return View();
        }

        // POST: Admin/Products/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ProductId,GroupId,Title,ShortDescription,Description,Price,Visit,Tags,ImageName,RegisterDate")] Product product,
            IFormFile? imgUp)
        {

            if (ModelState.IsValid)
            {
                if (imgUp == null)
                {
                    product.ImageName = "nophoto.png";
                }
                else
                {
                    string ex = Path.GetExtension(imgUp.FileName);
                    product.ImageName = Guid.NewGuid().ToString() + ex;
                    string savePath = Path
                   .Combine(Directory.GetCurrentDirectory(), "wwwroot/photo", product.ImageName);
                    using (var stream = new FileStream(savePath, FileMode.Create))
                    {
                        imgUp.CopyTo(stream);
                    }
                }
                _context.Add(product);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["GroupId"] = new SelectList(_context.ProductGroups, "GroupId", "GroupTitle", product.GroupId);
            return View(product);
        }

        // GET: Admin/Products/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            ViewData["GroupId"] = new SelectList(_context.ProductGroups, "GroupId", "GroupTitle", product.GroupId);
            return View(product);
        }

        // POST: Admin/Products/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ProductId,GroupId,Title,ShortDescription,Description,Price,Visit,Tags,ImageName,RegisterDate")] Product product, IFormFile? imgUp)
        {
            if (id != product.ProductId)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                ViewData["GroupId"] = new SelectList(_context.ProductGroups, "GroupId", "GroupTitle", product.GroupId);
                return View(product);
            }
            try
            {
                if (imgUp != null)
                {
                    if (product.ImageName != "nophoto.png")
                    {
                        string deletePath = Path
                         .Combine(Directory.GetCurrentDirectory(), "wwwroot/photo", product.ImageName);
                        if (System.IO.File.Exists(deletePath))
                        {
                            System.IO.File.Delete(deletePath);
                        }
                    }
                    string ex = Path.GetExtension(imgUp.FileName);
                    product.ImageName = Guid.NewGuid().ToString() + ex;
                    string savePath = Path
                   .Combine(Directory.GetCurrentDirectory(), "wwwroot/photo", product.ImageName);
                    using (var stream = new FileStream(savePath, FileMode.Create))
                    {
                        imgUp.CopyTo(stream);
                    }
                }
                _context.Update(product);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProductExists(product.ProductId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: Admin/Products/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }


            var product = await _context.Products
                .Include(p => p.ProductGroup)
                .FirstOrDefaultAsync(m => m.ProductId == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // POST: Admin/Products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
            }
            if (product.ImageName != "nophoto.png")

            {
                string deletePath = Path
                 .Combine(Directory.GetCurrentDirectory(), "wwwroot/photo", product.ImageName);
                if (System.IO.File.Exists(deletePath))
                {
                    System.IO.File.Delete(deletePath);
                }
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ProductExists(int id)
        {
            return _context.Products.Any(e => e.ProductId == id);
        }
    }
}
