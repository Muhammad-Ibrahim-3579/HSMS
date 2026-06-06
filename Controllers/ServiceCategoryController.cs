using HSMS.Data;
using HSMS.Models;
using Microsoft.AspNetCore.Mvc;


namespace HSMS.Controllers
{
    public class ServiceCategoryController : Controller
    {
        private readonly AppDbContext _db;

        public ServiceCategoryController(AppDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
         
            return View(_db.ServiceCategories.ToList());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(ServiceCategory category)
        {
            if (ModelState.IsValid)
            {
                _db.ServiceCategories.Add(category);
                _db.SaveChanges();
                TempData["Success"] = "Category added successfully.";
                return RedirectToAction("Index");
            }
            return View(category);
        }

        public IActionResult Edit(int id)
        {
            var category = _db.ServiceCategories.Find(id);
            if (category == null) return NotFound();
            return View(category);
        }

        [HttpPost]
        public IActionResult Edit(ServiceCategory category)
        {
            if (ModelState.IsValid)
            {
                _db.ServiceCategories.Update(category);
                _db.SaveChanges();
                TempData["Success"] = "Category updated successfully.";
                return RedirectToAction("Index");
            }
            return View(category);
        }

        public IActionResult Delete(int id)
        {
            var category = _db.ServiceCategories.Find(id);
            if (category == null) return NotFound();
            _db.ServiceCategories.Remove(category);
            _db.SaveChanges();
            TempData["Success"] = "Category deleted.";
            return RedirectToAction("Index");
        }
    }
}