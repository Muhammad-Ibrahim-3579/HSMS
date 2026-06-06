using HSMS.Data;
using HSMS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;


namespace HSMS.Controllers
{
    public class JobReportController : Controller
    {
        private readonly AppDbContext _db;
        public JobReportController(AppDbContext db) { _db = db; }

        public IActionResult Index()
        {
            var jobs = _db.JobReports
                .Include(j => j.Dispatch)
                    .ThenInclude(d => d.Worker1)
                .Include(j => j.Dispatch)
                    .ThenInclude(d => d.Worker2)
                .ToList();
            return View(jobs);
        }

        public IActionResult Create()
        {
            ViewBag.Dispatches = new SelectList(
                _db.Dispatches.Where(d => d.DispatchStatus == "Scheduled").ToList(),
                "DispatchId", "DispatchStatus");
            return View();
        }

        [HttpPost]
        public IActionResult Create(JobReport report)
        {
            if (ModelState.IsValid)
            {
                report.CompletedAt = DateTime.UtcNow;
                _db.JobReports.Add(report);
                var dispatch = _db.Dispatches.Find(report.DispatchId);
                if (dispatch != null) dispatch.DispatchStatus = "Completed";
                _db.SaveChanges();
                TempData["Success"] = "Job report filed. Proceed to Payment.";
                return RedirectToAction("Index");
            }
            ViewBag.Dispatches = new SelectList(_db.Dispatches.ToList(), "DispatchId", "DispatchStatus");
            return View(report);
        }

        public IActionResult Edit(int id)
        {
            var report = _db.JobReports.Find(id);
            if (report == null) return NotFound();
            ViewBag.Dispatches = new SelectList(_db.Dispatches.ToList(), "DispatchId", "DispatchStatus", report.DispatchId);
            return View(report);
        }

        [HttpPost]
        public IActionResult Edit(JobReport report)
        {
            if (ModelState.IsValid)
            {
                _db.JobReports.Update(report);
                _db.SaveChanges();
                TempData["Success"] = "Job report updated.";
                return RedirectToAction("Index");
            }
            ViewBag.Dispatches = new SelectList(_db.Dispatches.ToList(), "DispatchId", "DispatchStatus");
            return View(report);
        }
    }
}