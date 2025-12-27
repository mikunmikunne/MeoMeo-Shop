using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using Web3.AppData;
using Web3.Models;

namespace Web3.Controllers
{
    public class CartController : Controller
    {
        private readonly AppDBContext _context;
        private const string SessionKeyCart = "Cart.Session";

        public CartController(AppDBContext context)
        {
            _context = context;
        }

        // GET: /Cart
        public IActionResult Index()
        {
            var cart = GetCartFromSession();
            return View(cart);
        }

        // POST: /Cart/Add
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int productId, int quantity = 1)
        {
            if (quantity < 1) quantity = 1;

            var product = await _context.Products.FindAsync(productId);
            if (product == null) return NotFound();

            var cart = GetCartFromSession();

            var existing = cart.Items.FirstOrDefault(i => i.ProductId == productId);
            if (existing != null)
            {
                existing.Quantity += quantity;
            }
            else
            {
                cart.Items.Add(new CartItem
                {
                    ProductId = product.Id,
                    Name = product.Name,
                    ImageUrl = product.ImageUrl,
                    Price = product.Price,
                    Quantity = quantity
                });
            }

            SaveCartToSession(cart);

            // Redirect to cart page
            return RedirectToAction("Index");
        }

        // POST: /Cart/Update
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update(int productId, int quantity)
        {
            var cart = GetCartFromSession();
            var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);
            if (item != null)
            {
                if (quantity <= 0)
                {
                    cart.Items.Remove(item);
                }
                else
                {
                    item.Quantity = quantity;
                }
                SaveCartToSession(cart);
            }
            return RedirectToAction("Index");
        }

        // POST: /Cart/Remove
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Remove(int productId)
        {
            var cart = GetCartFromSession();
            var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);
            if (item != null)
            {
                cart.Items.Remove(item);
                SaveCartToSession(cart);
            }
            return RedirectToAction("Index");
        }

        // GET: /Cart/Checkout
        public IActionResult Checkout()
        {
            var cart = GetCartFromSession();
            return View(cart);
        }

        // POST: /Cart/Confirm
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Confirm()
        {
            // In a real app you'd create an order record, process payment, etc.
            // Here we just clear the cart and show a simple confirmation.
            HttpContext.Session.Remove(SessionKeyCart);
            return RedirectToAction("Receipt");
        }

        // GET: /Cart/Receipt
        public IActionResult Receipt()
        {
            // Optionally show a thank-you / empty receipt page
            return View();
        }

        private Cart GetCartFromSession()
        {
            var json = HttpContext.Session.GetString(SessionKeyCart);
            if (string.IsNullOrEmpty(json)) return new Cart();
            try
            {
                return JsonSerializer.Deserialize<Cart>(json) ?? new Cart();
            }
            catch
            {
                return new Cart();
            }
        }

        private void SaveCartToSession(Cart cart)
        {
            var json = JsonSerializer.Serialize(cart);
            HttpContext.Session.SetString(SessionKeyCart, json);
        }
    }
}
