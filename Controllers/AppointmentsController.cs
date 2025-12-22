using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyTiemCatToc.Models;

namespace QuanLyTiemCatToc.Controllers
{
    public class AppointmentsController : Controller
    {
        private readonly QuanLyTiemCatTocContext _context;

        public AppointmentsController(QuanLyTiemCatTocContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult MyAppointments()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MyAppointments(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
            {
                ModelState.AddModelError("", "Vui lòng nhập số điện thoại.");
                return View();
            }

            var appointments = await _context.Appointments
                .Include(a => a.Customer)
                .Include(a => a.AppointmentDetails)
                    .ThenInclude(x => x.Service)
                .Include(a => a.Staff)
                .Where(a => a.Customer.Phone == phone)
                .OrderByDescending(a => a.AppointmentDate)
                .ThenByDescending(a => a.AppointmentTime)
                .ToListAsync();

            ViewBag.Phone = phone;
            return View(appointments);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var apt = await _context.Appointments.FindAsync(id);
            if (apt != null && apt.Status != "Completed" && apt.Status != "Cancelled")
            {
                apt.Status = "Cancelled";
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Đã hủy lịch hẹn.";
            }
            return RedirectToAction("MyAppointments");
        }
    }
}

