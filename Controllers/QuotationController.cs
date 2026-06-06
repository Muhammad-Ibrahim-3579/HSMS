using HSMS.Data;
using HSMS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HSMS.Controllers
{
    public class QuotationController : Controller
    {
        private readonly AppDbContext _db;
        public QuotationController(AppDbContext db) { _db = db; }

        public IActionResult Index()
        {
            var quotations = _db.Quotations
                .Include(q => q.InspectionReport)
                    .ThenInclude(i => i.ServiceRequest)
                        .ThenInclude(s => s.Customer)
                .ToList();
            return View(quotations);
        }

        public IActionResult Create()
        {
            ViewBag.Inspections = new SelectList(
                _db.InspectionReports.Include(i => i.ServiceRequest)
                .ThenInclude(s => s.Customer).ToList(),
                "InspectionId", "ProblemFound");
            return View();
        }

        [HttpPost]
        public IActionResult Create(Quotation quotation)
        {
            if (ModelState.IsValid)
            {
                quotation.CreatedAt = DateTime.UtcNow;
                quotation.CustomerApproval = "Pending";
                _db.Quotations.Add(quotation);
                _db.SaveChanges();
                TempData["Success"] = "Quotation created successfully.";
                return RedirectToAction("Index");
            }
            ViewBag.Inspections = new SelectList(_db.InspectionReports.ToList(), "InspectionId", "ProblemFound");
            return View(quotation);
        }

        public IActionResult Approve(int id)
        {
            using var transaction = _db.Database.BeginTransaction();
            try
            {
                var quotation = _db.Quotations.Find(id);
                if (quotation == null) return NotFound();

                quotation.CustomerApproval = "Approved";
                quotation.ApprovalTime = DateTime.UtcNow;

                var inspection = _db.InspectionReports.Find(quotation.InspectionId);
                if (inspection != null)
                {
                    var request = _db.ServiceRequests.Find(inspection.RequestId);
                    if (request != null) request.Status = "Approved";
                }

                _db.SaveChanges();
                transaction.Commit();
                TempData["Success"] = "Quotation approved. Proceed to Dispatch.";
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                TempData["Error"] = "Approval failed: " + ex.Message;
            }
            return RedirectToAction("Index");
        }

        public IActionResult Reject(int id)
        {
            var quotation = _db.Quotations.Find(id);
            if (quotation == null) return NotFound();
            quotation.CustomerApproval = "Rejected";
            _db.SaveChanges();
            TempData["Success"] = "Quotation rejected.";
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var quotation = _db.Quotations.Find(id);
            if (quotation == null) return NotFound();
            ViewBag.Inspections = new SelectList(_db.InspectionReports.ToList(), "InspectionId", "ProblemFound", quotation.InspectionId);
            return View(quotation);
        }

        [HttpPost]
        public IActionResult Edit(Quotation quotation)
        {
            if (ModelState.IsValid)
            {
                _db.Quotations.Update(quotation);
                _db.SaveChanges();
                TempData["Success"] = "Quotation updated.";
                return RedirectToAction("Index");
            }
            ViewBag.Inspections = new SelectList(_db.InspectionReports.ToList(), "InspectionId", "ProblemFound");
            return View(quotation);
        }
    }
}