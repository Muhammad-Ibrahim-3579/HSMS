using HSMS.Data;
using HSMS.Models;
using Microsoft.AspNetCore.Mvc;


namespace HSMS.Controllers
{
    public class WorkerController : Controller
    {
        private readonly AppDbContext _db;
        public WorkerController(AppDbContext db) { _db = db; }

        public IActionResult Index()
        {
            return View(_db.Workers.ToList());
        }

        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(Worker worker)
        {
            if (ModelState.IsValid)
            {
                worker.JoiningDate = DateTime.UtcNow;
                _db.Workers.Add(worker);
                _db.SaveChanges();
                TempData["Success"] = "Worker added successfully.";
                return RedirectToAction("Index");
            }
            return View(worker);
        }

        public IActionResult Edit(int id)
        {
            var worker = _db.Workers.Find(id);
            if (worker == null) return NotFound();
            return View(worker);
        }

        [HttpPost]
        public IActionResult Edit(Worker worker)
        {
            if (ModelState.IsValid)
            {
                _db.Workers.Update(worker);
                _db.SaveChanges();
                TempData["Success"] = "Worker updated.";
                return RedirectToAction("Index");
            }
            return View(worker);
        }

        public IActionResult Delete(int id)
        {
            var worker = _db.Workers.Find(id);
            if (worker == null) return NotFound();
            _db.Workers.Remove(worker);
            _db.SaveChanges();
            TempData["Success"] = "Worker deleted.";
            return RedirectToAction("Index");
        }
    }
}