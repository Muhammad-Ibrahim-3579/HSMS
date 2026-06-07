using HSMS.Data;
using HSMS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;


namespace HSMS.Controllers
{
    public class PaymentController : Controller
    {
        private readonly AppDbContext _db;
        public PaymentController(AppDbContext db) { _db = db; }

        public IActionResult Index()
        {
            var payments = _db.Payments
                .Include(p => p.JobReport)
                .ToList();
            return View(payments);
        }

        public IActionResult Create()
        {
            ViewBag.Jobs = new SelectList(
                _db.JobReports.Where(j => j.QcResult == "Passed").ToList(),
                "JobId", "WorkDone");
            return View();
        }

        [HttpPost]
        [HttpPost]
        public IActionResult Create(Payment payment)
        {
            using var transaction = _db.Database.BeginTransaction();
            try
            {
                if (ModelState.IsValid)
                {
                    payment.PaymentStatus = "Collected";
                    payment.PaidAt = DateTime.UtcNow;
                    payment.InvoiceNumber = "INV-" + DateTime.UtcNow.Year + "-" +
                        payment.JobId.ToString().PadLeft(4, '0');

                    _db.Payments.Add(payment);

                    var job = _db.JobReports.Find(payment.JobId);
                    if (job != null)
                    {
                        var dispatch = _db.Dispatches.Find(job.DispatchId);
                        if (dispatch != null)
                        {
                            var w1 = _db.Workers.Find(dispatch.Worker1Id);
                            var w2 = _db.Workers.Find(dispatch.Worker2Id);
                            if (w1 != null) w1.IsAvailable = true;
                            if (w2 != null) w2.IsAvailable = true;
                        }
                    }

                    _db.SaveChanges();
                    transaction.Commit();
                    TempData["Success"] = "Payment collected. Invoice issued. Workers freed.";
                    return RedirectToAction("Index");
                }
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                TempData["Error"] = "Payment failed: " + ex.Message;
            }
            ViewBag.Jobs = new SelectList(_db.JobReports.ToList(), "JobId", "WorkDone");
            return View(payment);
        }

        public IActionResult Edit(int id)
        {
            var payment = _db.Payments.Find(id);
            if (payment == null) return NotFound();
            ViewBag.Jobs = new SelectList(_db.JobReports.ToList(), "JobId", "WorkDone", payment.JobId);
            return View(payment);
        }

        [HttpPost]
        public IActionResult Edit(Payment payment)
        {
            if (ModelState.IsValid)
            {
                _db.Payments.Update(payment);
                _db.SaveChanges();
                TempData["Success"] = "Payment updated.";
                return RedirectToAction("Index");
            }
            ViewBag.Jobs = new SelectList(_db.JobReports.ToList(), "JobId", "WorkDone");
            return View(payment);
        }
    }
}