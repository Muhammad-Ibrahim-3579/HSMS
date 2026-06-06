using HSMS.Data;
using HSMS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HSMS.Controllers
{
    public class FollowUpController : Controller
    {
        private readonly AppDbContext _db;
        public FollowUpController(AppDbContext db) { _db = db; }

        public IActionResult Index()
        {
            var followups = _db.FollowUps
                .Include(f => f.Payment)
                    .ThenInclude(p => p.JobReport)
                .ToList();
            return View(followups);
        }

        public IActionResult Create()
        {
            ViewBag.Payments = new SelectList(
                _db.Payments.Where(p => p.PaymentStatus == "Collected").ToList(),
                "PaymentId", "InvoiceNumber");
            return View();
        }

        [HttpPost]
        public IActionResult Create(FollowUp followup)
        {
            if (ModelState.IsValid)
            {
                followup.ScheduledAt = DateTime.UtcNow.AddHours(48);
                _db.FollowUps.Add(followup);
                _db.SaveChanges();
                TempData["Success"] = "Follow-up logged successfully.";
                return RedirectToAction("Index");
            }
            ViewBag.Payments = new SelectList(_db.Payments.ToList(), "PaymentId", "InvoiceNumber");
            return View(followup);
        }

        public IActionResult Edit(int id)
        {
            var followup = _db.FollowUps.Find(id);
            if (followup == null) return NotFound();
            ViewBag.Payments = new SelectList(_db.Payments.ToList(), "PaymentId", "InvoiceNumber", followup.PaymentId);
            return View(followup);
        }

        [HttpPost]
        public IActionResult Edit(FollowUp followup)
        {
            if (ModelState.IsValid)
            {
                _db.FollowUps.Update(followup);
                _db.SaveChanges();
                TempData["Success"] = "Follow-up updated.";
                return RedirectToAction("Index");
            }
            ViewBag.Payments = new SelectList(_db.Payments.ToList(), "PaymentId", "InvoiceNumber");
            return View(followup);
        }
    }
}