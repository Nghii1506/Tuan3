using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using _31241022898_NguyenHoangBaoNghi.Data;
using _31241022898_NguyenHoangBaoNghi.Models;
using _31241022898_NguyenHoangBaoNghi.Services;

namespace _31241022898_NguyenHoangBaoNghi.Controllers
{
    public class CartController : Controller
    {
        private const string CartSessionKey = "ShoppingCart";
        private readonly ApplicationDbContext _context;
        private readonly EmailSender _emailSender;

        public CartController(ApplicationDbContext context, EmailSender emailSender)
        {
            _context = context;
            _emailSender = emailSender;
        }

        private List<CartItem> GetCart()
        {
            var json = HttpContext.Session.GetString(CartSessionKey);
            if (string.IsNullOrEmpty(json))
                return new List<CartItem>();
            return JsonSerializer.Deserialize<List<CartItem>>(json) ?? new List<CartItem>();
        }

        private void SaveCart(List<CartItem> cart)
        {
            var json = JsonSerializer.Serialize(cart);
            HttpContext.Session.SetString(CartSessionKey, json);
        }

        public IActionResult Index()
        {
            var cart = GetCart();
            ViewBag.GrandTotal = cart.Sum(x => x.Total);
            return View(cart);
        }

        public async Task<IActionResult> AddToCart(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();

            var cart = GetCart();
            var item = cart.FirstOrDefault(x => x.Product.Id == id);
            if (item != null)
            {
                item.Quantity++;
            }
            else
            {
                cart.Add(new CartItem { Product = product, Quantity = 1 });
            }

            SaveCart(cart);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Remove(int id)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(x => x.Product.Id == id);
            if (item != null)
            {
                cart.Remove(item);
                SaveCart(cart);
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: /Cart/Checkout
        [HttpGet]
        public IActionResult Checkout()
        {
            var cart = GetCart();
            if (!cart.Any())
            {
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Cart = cart;
            ViewBag.GrandTotal = cart.Sum(x => x.Total);
            return View(new Order());
        }

        // POST: /Cart/Checkout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(Order order)
        {
            var cart = GetCart();
            if (!cart.Any())
            {
                return RedirectToAction(nameof(Index));
            }

            if (ModelState.IsValid)
            {
                order.OrderDate = DateTime.Now;
                order.TotalAmount = cart.Sum(x => x.Total);

                foreach (var item in cart)
                {
                    order.OrderDetails.Add(new OrderDetail
                    {
                        ProductId = item.Product.Id,
                        Quantity = item.Quantity,
                        UnitPrice = item.Product.Price
                    });
                }

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();

                // Tạo nội dung Email xác nhận đơn hàng dạng HTML
                var sb = new StringBuilder();
                sb.Append($"<h2>Cảm ơn {order.CustomerName} đã đặt hàng tại Cửa hàng Mỹ phẩm Chính hãng!</h2>");
                sb.Append($"<p><strong>Mã đơn hàng:</strong> #{order.Id}</p>");
                sb.Append($"<p><strong>Ngày đặt:</strong> {order.OrderDate:dd/MM/yyyy HH:mm}</p>");
                sb.Append($"<p><strong>Số điện thoại:</strong> {order.Phone}</p>");
                sb.Append($"<p><strong>Địa chỉ giao hàng:</strong> {order.Address}</p>");
                if (!string.IsNullOrWhiteSpace(order.Note))
                {
                    sb.Append($"<p><strong>Ghi chú:</strong> {order.Note}</p>");
                }

                sb.Append("<table border='1' cellpadding='8' cellspacing='0' style='border-collapse: collapse; width: 100%; margin-top: 12px;'>");
                sb.Append("<thead style='background-color: #f8f9fa;'><tr><th>Sản phẩm</th><th>Đơn giá</th><th>Số lượng</th><th>Thành tiền</th></tr></thead><tbody>");
                foreach (var item in cart)
                {
                    sb.Append($"<tr><td>{item.Product.Name}</td><td>{item.Product.Price:N0} đ</td><td>{item.Quantity}</td><td>{item.Total:N0} đ</td></tr>");
                }
                sb.Append("</tbody></table>");
                sb.Append($"<h3 style='color: #dc3545; margin-top: 15px;'>Tổng thanh toán: {order.TotalAmount:N0} đ</h3>");

                try
                {
                    await _emailSender.SendEmailAsync(
                        order.Email,
                        $"Xác nhận đơn hàng #{order.Id} - Cửa hàng Mỹ phẩm Chính hãng",
                        sb.ToString()
                    );
                }
                catch (Exception ex)
                {
                    // Lưu thông báo nếu gửi mail gặp sự cố mạng/SMTP nhưng vẫn hoàn tất đơn hàng
                    TempData["EmailWarning"] = "Đơn hàng đã được lưu nhưng chưa gửi được email: " + ex.Message;
                }

                // Xóa giỏ hàng sau khi đặt thành công
                HttpContext.Session.Remove(CartSessionKey);

                return RedirectToAction(nameof(OrderSuccess), new { id = order.Id });
            }

            ViewBag.Cart = cart;
            ViewBag.GrandTotal = cart.Sum(x => x.Total);
            return View(order);
        }

        // GET: /Cart/OrderSuccess/5
        public IActionResult OrderSuccess(int id)
        {
            ViewBag.OrderId = id;
            ViewBag.EmailWarning = TempData["EmailWarning"];
            return View();
        }
    }
}