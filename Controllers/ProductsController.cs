using Assignment1.Models;
using Microsoft.AspNetCore.Mvc;

namespace Assignment1.Controllers
{ 
    [Route("Products")]
    public class ProductsController : Controller
    {
        private static readonly List<Product> products = new()
        {
            new Product { Id = 1, Name = "Laptop", Category = "Electronics", Price = 1200, InStock = true, DateAdded = DateTime.Now.AddDays(-10) },
            new Product { Id = 2, Name = "Headphones", Category = "Electronics", Price = 150, InStock = true, DateAdded = DateTime.Now.AddDays(-40) },
            new Product { Id = 3, Name = "Desk Chair", Category = "Furniture", Price = 300, InStock = false, DateAdded = DateTime.Now.AddDays(-5) },
            // Add at least 8 products across 3 categories
        };

        [HttpGet("")]
        public IActionResult Index() => View(products);

        [HttpGet("Details/{id:int}")]
        public IActionResult Details(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null) return NotFound();
            return View(product);
        }

        [HttpGet("Category/{category:alpha}")]
        public IActionResult ByCategory(string category)
        {
            var filtered = products.Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase)).ToList();
            ViewData["Category"] = category;
            return View(filtered);
        }

        [HttpGet("Search")]
        public IActionResult Search(string keyword)
        {
            var results = products.Where(p => p.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase)).ToList();
            return View("Index", results);
        }

        [HttpGet("New")]
        public IActionResult NewArrivals()
        {
            var newProducts = products.Where(p => p.IsNewArrival).ToList();
            return View("Index", newProducts);
        }
    }
}
