using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyTiemCatToc.Models;

namespace QuanLyTiemCatToc.Controllers
{
    public class InvoicesController : Controller
    {
        private readonly QuanLyTiemCatTocContext _context;

        public InvoicesController(QuanLyTiemCatTocContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult History()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> History(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
            {
                ModelState.AddModelError("", "Vui lòng nhập số điện thoại.");
                return View();
            }

            var invoices = await _context.Invoices
                .Include(i => i.Customer)
                .Include(i => i.Staff)
                .Include(i => i.InvoiceDetails)
                    .ThenInclude(d => d.Service)
                .Where(i => i.Customer.Phone == phone)
                .OrderByDescending(i => i.CreatedAt)
                .ToListAsync();

            ViewBag.Phone = phone;
            return View(invoices);
        }

        public async Task<IActionResult> Details(int id)
        {
            var invoice = await _context.Invoices
                .Include(i => i.Customer)
                .Include(i => i.Staff)
                .Include(i => i.InvoiceDetails)
                    .ThenInclude(d => d.Service)
                .FirstOrDefaultAsync(i => i.InvoiceId == id);

            if (invoice == null) return NotFound();
            return View(invoice);
        }
    }
}

