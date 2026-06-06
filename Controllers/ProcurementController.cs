using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using HSMS.Data;
using HSMS.Models;

namespace HSMS.Controllers
{
    public class ProcurementController : Controller
    {
        private readonly AppDbContext _db;
        public ProcurementController(AppDbContext db) { _db = db; }

        public IActionResult Index()
        {
            return View(_db.Procurements.ToList());
        }

        public IActionResult Create()
        {
            ViewBag.Quotations = new SelectList(
                _db.Quotations.Where(q => q.CustomerApproval == "Approved").ToList(),
                "QuotationId", "Notes");
            return View();
        }

        [HttpPost]
        public IActionResult Create(Procurement procurement)
        {
            if (ModelState.IsValid)
            {
                _db.Procurements.Add(procurement);
                _db.SaveChanges();
                TempData["Success"] = "Procurement record saved.";
                return RedirectToAction("Index");
            }
            ViewBag.Quotations = new SelectList(_db.Quotations.ToList(), "QuotationId", "Notes");
            return View(procurement);
        }

        public IActionResult Edit(int id)
        {
            var p = _db.Procurements.Find(id);
            if (p == null) return NotFound();
            ViewBag.Quotations = new SelectList(_db.Quotations.ToList(), "QuotationId", "Notes", p.QuotationId);
            return View(p);
        }

        [HttpPost]
        public IActionResult Edit(Procurement procurement)
        {
            if (ModelState.IsValid)
            {
                _db.Procurements.Update(procurement);
                _db.SaveChanges();
                TempData["Success"] = "Procurement updated.";
                return RedirectToAction("Index");
            }
            ViewBag.Quotations = new SelectList(_db.Quotations.ToList(), "QuotationId", "Notes");
            return View(procurement);
        }

        public IActionResult Delete(int id)
        {
            var p = _db.Procurements.Find(id);
            if (p == null) return NotFound();
            _db.Procurements.Remove(p);
            _db.SaveChanges();
            TempData["Success"] = "Record deleted.";
            return RedirectToAction("Index");
        }
    }
}