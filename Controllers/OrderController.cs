using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HSMS.Data;

namespace HSMS.Controllers
{
    public class OrderController : Controller
    {
        private readonly AppDbContext _db;
        public OrderController(AppDbContext db) { _db = db; }

        public IActionResult Index()
        {
            ViewData["Title"] = "All Orders";
            ViewData["Subtitle"] = "Complete order registry across all layers";
            ViewData["ActivePage"] = "Orders";

            var requests = _db.ServiceRequests
                .Include(r => r.Customer)
                .Include(r => r.Category)
                .OrderByDescending(r => r.RequestDate)
                .ToList();

            return View(requests);
        }
    }
}