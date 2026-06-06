using HSMS.Data;
using HSMS.Models;
using Microsoft.AspNetCore.Mvc;


namespace HSMS.Controllers
{
    public class InspectorController : Controller
    {
        private readonly AppDbContext _db;
        public InspectorController(AppDbContext db) { _db = db; }

        public IActionResult Index()
        {
            return View(_db.Inspectors.ToList());
        }

        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(Inspector inspector)
        {
            if (ModelState.IsValid)
            {
                _db.Inspectors.Add(inspector);
                _db.SaveChanges();
                TempData["Success"] = "Inspector added successfully.";
                return RedirectToAction("Index");
            }
            return View(inspector);
        }

        public IActionResult Edit(int id)
        {
            var inspector = _db.Inspectors.Find(id);
            if (inspector == null) return NotFound();
            return View(inspector);
        }

        [HttpPost]
        public IActionResult Edit(Inspector inspector)
        {
            if (ModelState.IsValid)
            {
                _db.Inspectors.Update(inspector);
                _db.SaveChanges();
                TempData["Success"] = "Inspector updated.";
                return RedirectToAction("Index");
            }
            return View(inspector);
        }

        public IActionResult Delete(int id)
        {
            var inspector = _db.Inspectors.Find(id);
            if (inspector == null) return NotFound();
            _db.Inspectors.Remove(inspector);
            _db.SaveChanges();
            TempData["Success"] = "Inspector deleted.";
            return RedirectToAction("Index");
        }
    }
}