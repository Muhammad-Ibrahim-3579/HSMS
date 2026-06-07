using HSMS.Data;
using HSMS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HSMS.Controllers
{
    public class InspectionController : Controller
    {
        private readonly AppDbContext _db;
        public InspectionController(AppDbContext db) { _db = db; }

        public IActionResult Index()
        {
            var reports = _db.InspectionReports
                .Include(r => r.ServiceRequest).ThenInclude(s => s.Customer)
                .Include(r => r.Inspector1)
                .Include(r => r.Inspector2)
                .ToList();
            return View(reports);
        }

        public IActionResult Create()
        {
            ViewBag.Requests = new SelectList(
                _db.ServiceRequests.Include(r => r.Customer)
                .Where(r => r.Status == "Pending").ToList(),
                "RequestId", "ProblemDescription");
            ViewBag.Inspectors = _db.Inspectors.Where(i => i.IsAvailable).ToList();
            return View();
        }

        [HttpPost]
        public IActionResult Create(InspectionReport report)
        {
            if (ModelState.IsValid)
            {
                report.InspectionDate = DateTime.UtcNow;
                _db.InspectionReports.Add(report);
                var request = _db.ServiceRequests.Find(report.RequestId);
                if (request != null) request.Status = "Inspected";
                _db.SaveChanges();
                TempData["Success"] = "Inspection report filed successfully.";
                return RedirectToAction("Index");
            }
            ViewBag.Requests = new SelectList(_db.ServiceRequests.ToList(), "RequestId", "ProblemDescription");
            ViewBag.Inspectors = _db.Inspectors.ToList();
            return View(report);
        }

        public IActionResult Edit(int id)
        {
            var report = _db.InspectionReports.Find(id);
            if (report == null) return NotFound();
            ViewBag.Requests = new SelectList(_db.ServiceRequests.ToList(), "RequestId", "ProblemDescription", report.RequestId);
            ViewBag.Inspectors = _db.Inspectors.ToList();
            return View(report);
        }

        [HttpPost]
        public IActionResult Edit(InspectionReport report)
        {
            if (ModelState.IsValid)
            {
                _db.InspectionReports.Update(report);
                _db.SaveChanges();
                TempData["Success"] = "Inspection report updated.";
                return RedirectToAction("Index");
            }
            ViewBag.Requests = new SelectList(_db.ServiceRequests.ToList(), "RequestId", "ProblemDescription");
            ViewBag.Inspectors = _db.Inspectors.ToList();
            return View(report);
        }

        public IActionResult Delete(int id)
        {
            var report = _db.InspectionReports.Find(id);
            if (report == null) return NotFound();
            _db.InspectionReports.Remove(report);
            _db.SaveChanges();
            TempData["Success"] = "Inspection report deleted.";
            return RedirectToAction("Index");
        }
    }
}