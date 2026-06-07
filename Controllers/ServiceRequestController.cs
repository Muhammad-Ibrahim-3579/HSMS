using HSMS.Data;
using HSMS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;


namespace HSMS.Controllers
{
    public class ServiceRequestController : Controller
    {
        private readonly AppDbContext _db;
        public ServiceRequestController(AppDbContext db) { _db = db; }

        public IActionResult Index()
        {
            var requests = _db.ServiceRequests
                .Include(r => r.Customer)
                .Include(r => r.Category)
                .ToList();
            return View(requests);
        }

        public IActionResult Create()
        {
            ViewBag.Customers = new SelectList(_db.Customers.ToList(), "CustomerId", "FullName");
            ViewBag.Categories = new SelectList(_db.ServiceCategories.ToList(), "CategoryId", "CategoryName");
            return View();
        }

        [HttpPost]
        public IActionResult Create(ServiceRequest request)
        {
            if (ModelState.IsValid)
            {
                request.RequestDate = DateTime.UtcNow;
                request.Status = "Pending";
                _db.ServiceRequests.Add(request);
                _db.SaveChanges();
                TempData["Success"] = "Service request submitted successfully.";
                return RedirectToAction("Index");
            }
            ViewBag.Customers = new SelectList(_db.Customers.ToList(), "CustomerId", "FullName");
            ViewBag.Categories = new SelectList(_db.ServiceCategories.ToList(), "CategoryId", "CategoryName");
            return View(request);
        }

        public IActionResult Edit(int id)
        {
            var request = _db.ServiceRequests.Find(id);
            if (request == null) return NotFound();
            ViewBag.Customers = new SelectList(_db.Customers.ToList(), "CustomerId", "FullName", request.CustomerId);
            ViewBag.Categories = new SelectList(_db.ServiceCategories.ToList(), "CategoryId", "CategoryName", request.CategoryId);
            return View(request);
        }

        [HttpPost]
        public IActionResult Edit(ServiceRequest request)
        {
            if (ModelState.IsValid)
            {
                _db.ServiceRequests.Update(request);
                _db.SaveChanges();
                TempData["Success"] = "Request updated.";
                return RedirectToAction("Index");
            }
            ViewBag.Customers = new SelectList(_db.Customers.ToList(), "CustomerId", "FullName");
            ViewBag.Categories = new SelectList(_db.ServiceCategories.ToList(), "CategoryId", "CategoryName");
            return View(request);
        }

        public IActionResult Delete(int id)
        {
            var request = _db.ServiceRequests.Find(id);
            if (request == null) return NotFound();
            _db.ServiceRequests.Remove(request);
            _db.SaveChanges();
            TempData["Success"] = "Request deleted.";
            return RedirectToAction("Index");
        }
    }
}