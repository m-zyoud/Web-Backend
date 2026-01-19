using Microsoft.AspNetCore.Mvc;
using Webproject.Models;

namespace Webproject.Controllers
{
    public class HomeController : Controller
    {
        private ProductContext _context;

        public HomeController(ProductContext context)
        {
            _context = context;
        }

        public IActionResult Index(string searchString)
        {
            var products = _context.Products.ToList();

            if (!string.IsNullOrEmpty(searchString))
            {
               
                products = products.Where(p => p.Name.Contains(searchString)
                                            || p.Brand.Contains(searchString)).ToList();
            }

            
            return View(products);
        }
    }
}