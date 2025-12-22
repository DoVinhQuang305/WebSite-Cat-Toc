using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyTiemCatToc.Models;

namespace QuanLyTiemCatToc.Controllers
{
    public class FeedbackController : Controller
    {
        private readonly QuanLyTiemCatTocContext _context;

        public FeedbackController(QuanLyTiemCatTocContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var feedbacks = await _context.Feedbacks
                .Include(f => f.Customer)
                .Include(f => f.Service)
                .Include(f => f.Staff)
                .OrderByDescending(f => f.CreatedAt)
                .Take(20)
                .ToListAsync();

            return View(feedbacks);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string phone, int? serviceId, int? staffId, int rating, string? comment)
        {
            if (string.IsNullOrWhiteSpace(phone) || rating < 1 || rating > 5)
            {
                ModelState.AddModelError("", "Vui lòng nhập đầy đủ thông tin và đánh giá từ 1-5 sao.");
                return View();
            }

            var customer = await _context.Customers.FirstOrDefaultAsync(c => c.Phone == phone);
            if (customer == null)
            {
                ModelState.AddModelError("", "Không tìm thấy khách hàng với số điện thoại này.");
                return View();
            }

            var feedback = new Feedback
            {
                CustomerId = customer.CustomerId,
                ServiceId = serviceId,
                StaffId = staffId,
                Rating = rating,
                Comment = comment,
                CreatedAt = DateTime.Now
            };

            _context.Feedbacks.Add(feedback);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Cảm ơn bạn đã đánh giá!";
            return RedirectToAction("Index");
        }
    }
}

