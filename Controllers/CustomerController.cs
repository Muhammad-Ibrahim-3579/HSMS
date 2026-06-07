using HSMS.Data;
using HSMS.Models;
using Microsoft.AspNetCore.Mvc;

namespace HSMS.Controllers
    {
        public class CustomerController : Controller
        {
            private readonly AppDbContext _db;

            public CustomerController(AppDbContext db)
            {
                _db = db;
            }

            // GET - List all customers
            public IActionResult Index()
            {
                var customers = _db.Customers.ToList();
                return View(customers);
            }

            // GET - Show create form
            public IActionResult Create()
            {
                return View();
            }

            // POST - Save new customer
            [HttpPost]
            public IActionResult Create(Customer customer)
            {
                if (ModelState.IsValid)
                {
                    customer.CreatedAt = DateTime.UtcNow;
                    _db.Customers.Add(customer);
                    _db.SaveChanges();
                    TempData["Success"] = "Customer added successfully.";
                    return RedirectToAction("Index");
                }
                return View(customer);
            }

            // GET - Show edit form
            public IActionResult Edit(int id)
            {
                var customer = _db.Customers.Find(id);
                if (customer == null) return NotFound();
                return View(customer);
            }

            // POST - Save edited customer
            [HttpPost]
            public IActionResult Edit(Customer customer)
            {
                if (ModelState.IsValid)
                {
                    _db.Customers.Update(customer);
                    _db.SaveChanges();
                    TempData["Success"] = "Customer updated successfully.";
                    return RedirectToAction("Index");
                }
                return View(customer);
            }

            // GET - Delete customer
            public IActionResult Delete(int id)
            {
                var customer = _db.Customers.Find(id);
                if (customer == null) return NotFound();
                _db.Customers.Remove(customer);
                _db.SaveChanges();
                TempData["Success"] = "Customer deleted successfully.";
                return RedirectToAction("Index");
            }
        }
    }
