using Webproject.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Security.Claims;

namespace Webproject.Controllers
{
    [Authorize]
    public class ProductController : Controller
    {
        private readonly ProductContext _context;

        public ProductController(ProductContext context)
        {
            _context = context;
        }

        public IActionResult Index(string searchString)
        {
           
            var products = _context.Products.AsQueryable();

            // If user is logged in, filter by their ID
            if (int.TryParse(User.FindFirstValue("UserId"), out int userId))
            {
                products = products.Where(p => p.UserId == userId);
            }

            // Apply search filter if provided
            if (!string.IsNullOrEmpty(searchString))
            {
                products = products.Where(p =>
                    p.Name.Contains(searchString) || p.Brand.Contains(searchString));
            }

            return View(products.ToList());
        }


        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("Name,Price,CountryOfOrigin,Brand,ImageUrl")] Product product)
        {
            if (ModelState.IsValid)
            {
                // Get the user ID from the user's claims
                var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "UserId");
                if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId))
                {
                    product.UserId = userId;

                    _context.Add(product);
                    _context.SaveChanges(); 
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "User ID not found.");
                }
            }
            return View(product);
        }

        [HttpGet]
        public IActionResult Edit(int? id)
        {
            

            var product = _context.Products.Find(id); 
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, [Bind("ProductId,Name,Price,CountryOfOrigin,Brand,ImageUrl,UserId")] Product product)
        {
            if (id != product.ProductId || !ModelState.IsValid)
            {
                return View(product); // Return the view with errors if ID mismatch or model is invalid
            }

            _context.Update(product);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
       [HttpGet]
        public IActionResult Delete(int? id)
        {
            if (id == null || _context.Products == null)
            {
                return NotFound();
            }

            var product = _context.Products.FirstOrDefault(m => m.ProductId == id); 
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            if (_context.Products == null)
            {
                return Problem("Entity set 'ProductContext.Products'  is null.");
            }
            var product = _context.Products.Find(id);
            if (product != null)
            {
                _context.Products.Remove(product);
            }

            _context.SaveChanges();  
            return RedirectToAction(nameof(Index));
        }

        private bool ProductExists(int id)
        {
            return (_context.Products?.Any(e => e.ProductId == id)).GetValueOrDefault();
        }
    }
}