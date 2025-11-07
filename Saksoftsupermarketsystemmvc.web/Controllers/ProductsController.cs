using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Saksoftsupermarketsystemmvc.web.Models;

namespace Saksoftsupermarketsystemmvc.web.Controllers
{
    public class ProductsController : Controller
    {
        private readonly SaksoftSupermarketSystemContext _context;

        public ProductsController(SaksoftSupermarketSystemContext context)
        {
            _context = context;
        }

        // GET: Products
        public IActionResult Index()
        {
            var products = _context.Products.ToList();
            return View(products);
        }
    }
}
//        // GET: Products/Details/5
//        public async Task<IActionResult> Details(int? id)
//        {
//            if (id == null) return NotFound();

//            var product = await _context.Products
//                .Include(p => p.Category)
//                .FirstOrDefaultAsync(p => p.ProductId == id);

//            if (product == null) return NotFound();
//            return View(product);
//        }

//        // GET: Products/Create
//        public IActionResult Create()
//        {
//            ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "CategoryName");
//            return View();
//        }

//        // POST: Products/Create
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Create([Bind("ProductId,Name,CategoryId,UnitPrice,StockQty,ExpiryDate")] Product product)
//        {
//            if (ModelState.IsValid)
//            {
//                try
//                {
//                    _context.Products.Add(product);
//                    await _context.SaveChangesAsync();
//                    return RedirectToAction(nameof(Index));
//                }
//                catch (Exception ex)
//                {
//                    ModelState.AddModelError("", "Error creating product: " + ex.Message);
//                }
//            }

//            ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "CategoryName", product.CategoryId);
//            return View(product);
//        }

//        // GET: Products/Edit/5
//        public async Task<IActionResult> Edit(int? id)
//        {
//            if (id == null) return NotFound();

//            var product = await _context.Products.FindAsync(id);
//            if (product == null) return NotFound();

//            ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "CategoryName", product.CategoryId);
//            return View(product);
//        }

//        // POST: Products/Edit/5
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Edit(int id, [Bind("ProductId,Name,CategoryId,UnitPrice,StockQty,ExpiryDate")] Product product)
//        {
//            if (id != product.ProductId) return NotFound();

//            if (ModelState.IsValid)
//            {
//                try
//                {
//                    _context.Update(product);
//                    await _context.SaveChangesAsync();
//                }
//                catch (DbUpdateConcurrencyException)
//                {
//                    if (!_context.Products.Any(e => e.ProductId == product.ProductId))
//                        return NotFound();
//                    else
//                        throw;
//                }
//                return RedirectToAction(nameof(Index));
//            }

//            ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "CategoryName", product.CategoryId);
//            return View(product);
//        }

//        // GET: Products/Delete/5
//        public async Task<IActionResult> Delete(int? id)
//        {
//            if (id == null) return NotFound();

//            var product = await _context.Products
//                .Include(p => p.Category)
//                .FirstOrDefaultAsync(p => p.ProductId == id);

//            if (product == null) return NotFound();
//            return View(product);
//        }

//        // POST: Products/Delete/5
//        [HttpPost, ActionName("Delete")]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> DeleteConfirmed(int id)
//        {
//            var product = await _context.Products.FindAsync(id);
//            if (product != null)
//            {
//                _context.Products.Remove(product);
//                await _context.SaveChangesAsync();
//            }
//            return RedirectToAction(nameof(Index));
//        }
//    }
//}
