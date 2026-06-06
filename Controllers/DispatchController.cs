using HSMS.Data;
using HSMS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HSMS.Controllers
{
    public class DispatchController : Controller
    {
        private readonly AppDbContext _db;
        public DispatchController(AppDbContext db) { _db = db; }

        public IActionResult Index()
        {
            var dispatches = _db.Dispatches
                .Include(d => d.Quotation)
                .Include(d => d.Worker1)
                .Include(d => d.Worker2)
                .ToList();
            return View(dispatches);
        }

        public IActionResult Create()
        {
            ViewBag.Quotations = new SelectList(
                _db.Quotations.Where(q => q.CustomerApproval == "Approved").ToList(),
                "QuotationId", "Notes");
            ViewBag.Workers = _db.Workers.Where(w => w.IsAvailable).ToList();
            return View();
        }

        [HttpPost]
        [HttpPost]
        public IActionResult Create(Dispatch dispatch)
        {
            using var transaction = _db.Database.BeginTransaction();
            try
            {
                if (ModelState.IsValid)
                {
                    dispatch.DispatchStatus = "Scheduled";
                    _db.Dispatches.Add(dispatch);

                    var w1 = _db.Workers.Find(dispatch.Worker1Id);
                    var w2 = _db.Workers.Find(dispatch.Worker2Id);
                    if (w1 != null) w1.IsAvailable = false;
                    if (w2 != null) w2.IsAvailable = false;

                    var quotation = _db.Quotations.Find(dispatch.QuotationId);
                    if (quotation != null)
                    {
                        var inspection = _db.InspectionReports.Find(quotation.InspectionId);
                        if (inspection != null)
                        {
                            var request = _db.ServiceRequests.Find(inspection.RequestId);
                            if (request != null) request.Status = "Dispatched";
                        }
                    }

                    _db.SaveChanges();
                    transaction.Commit();
                    TempData["Success"] = "Dispatch created. Workers assigned.";
                    return RedirectToAction("Index");
                }
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                TempData["Error"] = "Dispatch failed: " + ex.Message;
            }
            ViewBag.Quotations = new SelectList(_db.Quotations.ToList(), "QuotationId", "Notes");
            ViewBag.Workers = _db.Workers.ToList();
            return View(dispatch);
        }

        public IActionResult Edit(int id)
        {
            var dispatch = _db.Dispatches.Find(id);
            if (dispatch == null) return NotFound();
            ViewBag.Quotations = new SelectList(_db.Quotations.ToList(), "QuotationId", "Notes", dispatch.QuotationId);
            ViewBag.Workers = _db.Workers.ToList();
            return View(dispatch);
        }

        [HttpPost]
        public IActionResult Edit(Dispatch dispatch)
        {
            if (ModelState.IsValid)
            {
                _db.Dispatches.Update(dispatch);
                _db.SaveChanges();
                TempData["Success"] = "Dispatch updated.";
                return RedirectToAction("Index");
            }
            ViewBag.Quotations = new SelectList(_db.Quotations.ToList(), "QuotationId", "Notes");
            ViewBag.Workers = _db.Workers.ToList();
            return View(dispatch);
        }
    }
}