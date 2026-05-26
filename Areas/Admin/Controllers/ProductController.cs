using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Practise4.DAL;
using Practise4.Models;
using Practise4.Utilities.ImageFile;
namespace Practise4.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles ="Admin")]
    public class ProductController : Controller
    {
        private readonly AppDbContext _context;

        private readonly IWebHostEnvironment _env;
        public ProductController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        public async Task<IActionResult> Index()
        {
            List<Product> products = await _context.Products.Include(x => x.Reviews).ToListAsync();
            return View(products);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Product product)
        {
            //    if (!ModelState.IsValid) return View(product);
            //if (product.ImageFile != null)
          //{ }
                product.ImageUrl = product.ImageFile.SaveImage(_env, "assets/img");
            
            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> SoftDelete(int id)
        {
            Product? member = await _context.Products
                .FirstOrDefaultAsync(x => x.Id == id);
            if (member == null) return NotFound();
            member.IsDeleted = true;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Update(int id)
        {
            Product? product = await _context.Products
                .FirstOrDefaultAsync(x => x.Id == id);
           if(product == null) return NotFound();
            return View(product);
        }
        [HttpPost]
        public async Task<IActionResult> Update(Product product)
        {
            if (!ModelState.IsValid) return View(product);
            Product? existProduct = await _context.Products
                .FirstOrDefaultAsync(x => x.Id == product.Id);
            if (existProduct == null) return NotFound();
            if(product.ImageFile != null)
            {
                product.ImageUrl = product.ImageFile.SaveImage(_env, "assets/img");
            }
            else
            {
                product.ImageUrl = existProduct.ImageUrl;
            }
            _context.Products.Update(product);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Restore(int id)
        {
            Product? product = await _context.Products
                .FirstOrDefaultAsync(x => x.Id == id);
            if(product == null) return NotFound();
            product.IsDeleted = false;
            _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

    }
}
