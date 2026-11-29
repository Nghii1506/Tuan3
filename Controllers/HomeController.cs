using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using _31241022898_NguyenHoangBaoNghi.Data;

namespace _31241022898_NguyenHoangBaoNghi.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _context.Products.ToListAsync();
            return View(products);
        }

        public IActionResult Privacy() => View();
    }
}