using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyTiemCatToc.Helpers;
using QuanLyTiemCatToc.Models;
using QuanLyTiemCatToc.Models.ViewModels;

namespace QuanLyTiemCatToc.Controllers;

public class CartController : Controller
{
    private readonly QuanLyTiemCatTocContext _context;

    public CartController(QuanLyTiemCatTocContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var model = new CartViewModel
        {
            Items = HttpContext.Session.GetCart()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int productId, int quantity = 1)
    {
        var product = await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.ProductId == productId && p.IsActive == true && p.StockQuantity > 0);

        if (product == null)
        {
            return BuildCartResponse(false, "Sản phẩm không tồn tại hoặc đã ngừng kinh doanh.");
        }

        var stockLimit = Math.Max(1, Math.Min(product.StockQuantity, 99));
        var productImage = string.IsNullOrWhiteSpace(product.ImageUrl)
            ? "https://images.unsplash.com/photo-1501426026826-31c667bdf23d?auto=format&fit=crop&w=800&q=80"
            : product.ImageUrl;
        quantity = Math.Clamp(quantity, 1, stockLimit);

        var cart = HttpContext.Session.GetCart();
        var item = cart.FirstOrDefault(i => i.ProductId == productId);

        if (item == null)
        {
            cart.Add(new CartItemViewModel
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                ImageUrl = productImage,
                UnitPrice = product.Price,
                Quantity = quantity
            });
        }
        else
        {
            var newQuantity = Math.Min(item.Quantity + quantity, stockLimit);
            item.Quantity = Math.Clamp(newQuantity, 1, stockLimit);
        }

        HttpContext.Session.SaveCart(cart);
        return BuildCartResponse(true, $"{product.ProductName} đã được thêm vào giỏ hàng.");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int productId, int quantity)
    {
        var cart = HttpContext.Session.GetCart();
        var item = cart.FirstOrDefault(i => i.ProductId == productId);
        if (item == null)
        {
            return BuildCartResponse(false, "Không tìm thấy sản phẩm trong giỏ hàng.", redirectToCart: true);
        }

        var product = await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.ProductId == productId);

        var stockLimit = product != null
            ? Math.Max(1, Math.Min(product.StockQuantity, 99))
            : 99;

        item.Quantity = Math.Clamp(quantity, 1, stockLimit);
        HttpContext.Session.SaveCart(cart);

        var message = product == null
            ? "Đã cập nhật số lượng sản phẩm."
            : $"Đã cập nhật số lượng (tối đa hiện tại: {stockLimit}).";
        return BuildCartResponse(true, message, redirectToCart: true);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Remove(int productId)
    {
        var cart = HttpContext.Session.GetCart();
        var item = cart.FirstOrDefault(i => i.ProductId == productId);
        if (item != null)
        {
            cart.Remove(item);
            HttpContext.Session.SaveCart(cart);
            return BuildCartResponse(true, "Đã xóa sản phẩm khỏi giỏ hàng.", redirectToCart: true);
        }

        return BuildCartResponse(false, "Không tìm thấy sản phẩm cần xóa.", redirectToCart: true);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Clear()
    {
        HttpContext.Session.ClearCart();
        return BuildCartResponse(true, "Đã dọn sạch giỏ hàng.", redirectToCart: true);
    }

    private CartViewModel BuildCartViewModel()
    {
        return new CartViewModel
        {
            Items = HttpContext.Session.GetCart()
        };
    }

    private IActionResult BuildCartResponse(bool success, string message, bool redirectToCart = false)
    {
        var cart = BuildCartViewModel();

        if (IsAjaxRequest())
        {
            return Json(new
            {
                success,
                message,
                cartQuantity = cart.TotalQuantity,
                cartTotal = cart.TotalAmount,
                cartTotalFormatted = cart.TotalAmount.ToString("N0")
            });
        }

        TempData[success ? "SuccessMessage" : "ErrorMessage"] = message;
        var referer = Request.Headers["Referer"].ToString();
        if (!string.IsNullOrWhiteSpace(referer) && !redirectToCart)
        {
            return Redirect(referer);
        }

        return RedirectToAction(nameof(Index));
    }

    private bool IsAjaxRequest()
    {
        return string.Equals(Request.Headers["X-Requested-With"], "XMLHttpRequest", StringComparison.OrdinalIgnoreCase);
    }
}
