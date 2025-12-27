using Microsoft.AspNetCore.Mvc;
using Web3.AppData;
using Web3.Models;

namespace Web3.Controllers
{
    public class ProductController : Controller
    {
        private readonly ILogger<ProductController> _logger;
        private readonly AppDBContext _context;

        public ProductController(ILogger<ProductController> logger, AppDBContext context)
        {
            _logger = logger;
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Detail(int Id)
        {
            Product product= new Product();
            product = _context.Products.Find(Id);
            return View(product);
        }

        public IActionResult ListPro(int Id)
        {
            List<Product> ListPro = _context.Products.Where(p => p.CategoryId == Id).ToList();
            return View(ListPro);
        }
    }
}
