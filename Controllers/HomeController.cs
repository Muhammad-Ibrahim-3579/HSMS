using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HSMS.Data;

namespace HSMS.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Error()
        {
            ViewData["Title"] = "Error";
            ViewData["ActivePage"] = "Dashboard";
            return View();
        }
        private readonly AppDbContext _db;
        public HomeController(AppDbContext db) { _db = db; }

        public IActionResult Index()
        {
            ViewData["Title"] = "Dashboard";
            ViewData["Subtitle"] = "Overview · All systems operational";
            ViewData["ActivePage"] = "Dashboard";

            ViewBag.TotalRequests = _db.ServiceRequests.Count();
            ViewBag.PendingRequests = _db.ServiceRequests.Count(r => r.Status == "Pending");
            ViewBag.TotalWorkers = _db.Workers.Count();
            ViewBag.AvailableWorkers = _db.Workers.Count(w => w.IsAvailable);
            ViewBag.TotalInspectors = _db.Inspectors.Count();
            ViewBag.TotalPayments = _db.Payments.Sum(p => (decimal?)p.Amount) ?? 0;
            ViewBag.RecentRequests = _db.ServiceRequests
                .Include(r => r.Customer)
                .Include(r => r.Category)
                .OrderByDescending(r => r.RequestDate)
                .Take(5)
                .ToList();
            // ArrayList — recent activity log
            var activityLog = new System.Collections.ArrayList();
            activityLog.Add("System started");
            activityLog.Add("Dashboard loaded");
            ViewBag.ActivityLog = activityLog;

            // Queue — pending requests in order of arrival
            var requestQueue = new Queue<string>();
            var pendingRequests = _db.ServiceRequests
                .Where(r => r.Status == "Pending")
                .OrderBy(r => r.RequestDate)
                .Take(5)
                .ToList();
            foreach (var r in pendingRequests)
                requestQueue.Enqueue("REQ-" + r.RequestId.ToString().PadLeft(4, '0'));
            ViewBag.RequestQueue = requestQueue;

            // Stack — last 5 actions (LIFO)
            var actionStack = new Stack<string>();
            actionStack.Push("Dashboard viewed");
            actionStack.Push("System initialized");
            ViewBag.ActionStack = actionStack;

            // HashSet — unique cities of customers
            var citySet = new HashSet<string>(
                _db.Customers.Select(c => c.City).Distinct().ToList()
            );
            ViewBag.UniqueCities = citySet;

            return View();
        }
    }
}