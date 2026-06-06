using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using HSMS.Data;
using HSMS.Models;
using System.Security.Cryptography;
using System.Text;

namespace HSMS.Controllers
{
    public class CustomerPortalController : Controller
    {
        private readonly AppDbContext _db;

        public CustomerPortalController(AppDbContext db)
        {
            _db = db;
        }

        // ═══ LANDING PAGE ═══
        public IActionResult Landing()
        {
            return View();
        }

        // ═══ REGISTER ═══
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true &&
                User.HasClaim("Portal", "Customer"))
                return RedirectToAction("Dashboard");
            return View();
        }

        [HttpPost]
        public IActionResult Register(string fullName, string phone,
            string email, string password, string city, string address)
        {
            try
            {
                if (_db.Customers.Any(c => c.Email == email))
                {
                    ViewBag.Error = "An account with this email already exists.";
                    return View();
                }

                var customer = new Customer
                {
                    FullName = fullName,
                    PhoneNumber = phone,
                    Email = email,
                    PasswordHash = HashPassword(password),
                    City = city,
                    Address = address ?? "Not provided",
                    CreatedAt = DateTime.UtcNow
                };

                _db.Customers.Add(customer);
                _db.SaveChanges();

                TempData["Success"] = "Account created! Please sign in.";
                return RedirectToAction("Login");
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Registration failed: " + ex.Message;
                return View();
            }
        }

        // ═══ LOGIN ═══
        public IActionResult Login()
        {
            if (User.Identity?.IsAuthenticated == true &&
                User.HasClaim("Portal", "Customer"))
                return RedirectToAction("Dashboard");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            try
            {
                var customer = _db.Customers
                    .FirstOrDefault(c => c.Email == email &&
                        c.PasswordHash == HashPassword(password));

                if (customer == null)
                {
                    ViewBag.Error = "Invalid email or password.";
                    return View();
                }

                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, customer.FullName),
                    new Claim(ClaimTypes.NameIdentifier,
                        customer.CustomerId.ToString()),
                    new Claim(ClaimTypes.Email, email),
                    new Claim("Portal", "Customer")
                };

                var identity = new ClaimsIdentity(claims,
                    CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    principal);

                return RedirectToAction("Dashboard");
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Login failed: " + ex.Message;
                return View();
            }
        }

        // ═══ LOGOUT ═══
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Landing");
        }

        // ═══ DASHBOARD ═══
        public IActionResult Dashboard()
        {
            if (!IsCustomerLoggedIn()) return RedirectToAction("Login");

            var customerId = GetCustomerId();
            var orders = _db.ServiceRequests
                .Include(r => r.Category)
                .Where(r => r.CustomerId == customerId)
                .OrderByDescending(r => r.RequestDate)
                .ToList();

            ViewBag.TotalOrders = orders.Count;
            ViewBag.PendingOrders = orders.Count(o => o.Status == "Pending");
            ViewBag.CompletedOrders = orders.Count(o =>
                o.Status == "Paid" || o.Status == "Completed");
            ViewBag.ActiveOrder = orders.FirstOrDefault(o =>
                o.Status != "Paid" && o.Status != "Closed");
            ViewBag.RecentOrders = orders.Take(3).ToList();

            return View();
        }

        // ═══ BOOK SERVICE ═══
        public IActionResult Book()
        {
            if (!IsCustomerLoggedIn()) return RedirectToAction("Login");
            ViewBag.Categories = _db.ServiceCategories.ToList();
            return View();
        }

        [HttpPost]
        public IActionResult Book(int categoryId, string problemDescription,
            string priority)
        {
            if (!IsCustomerLoggedIn()) return RedirectToAction("Login");

            using var transaction = _db.Database.BeginTransaction();
            try
            {
                var request = new ServiceRequest
                {
                    CustomerId = GetCustomerId(),
                    CategoryId = categoryId,
                    ProblemDescription = problemDescription,
                    Priority = priority ?? "Normal",
                    Status = "Pending",
                    RequestDate = DateTime.UtcNow
                };

                _db.ServiceRequests.Add(request);
                _db.SaveChanges();
                transaction.Commit();

                TempData["Success"] = "Service request submitted! " +
                    "Our team will contact you shortly.";
                return RedirectToAction("MyOrders");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                ViewBag.Error = "Booking failed: " + ex.Message;
                ViewBag.Categories = _db.ServiceCategories.ToList();
                return View();
            }
        }

        // ═══ MY ORDERS ═══
        public IActionResult MyOrders()
        {
            if (!IsCustomerLoggedIn()) return RedirectToAction("Login");

            var customerId = GetCustomerId();
            var orders = _db.ServiceRequests
                .Include(r => r.Category)
                .Where(r => r.CustomerId == customerId)
                .OrderByDescending(r => r.RequestDate)
                .ToList();

            return View(orders);
        }

        // ═══ ORDER DETAIL ═══
        public IActionResult OrderDetail(int id)
        {
            if (!IsCustomerLoggedIn()) return RedirectToAction("Login");

            var customerId = GetCustomerId();
            var request = _db.ServiceRequests
                .Include(r => r.Category)
                .FirstOrDefault(r => r.RequestId == id &&
                    r.CustomerId == customerId);

            if (request == null) return NotFound();

            var inspection = _db.InspectionReports
                .FirstOrDefault(i => i.RequestId == id);
            var quotation = inspection != null
                ? _db.Quotations
                    .FirstOrDefault(q => q.InspectionId == inspection.InspectionId)
                : null;
            var dispatch = quotation != null
                ? _db.Dispatches
                    .Include(d => d.Worker1)
                    .Include(d => d.Worker2)
                    .FirstOrDefault(d => d.QuotationId == quotation.QuotationId)
                : null;
            var jobReport = dispatch != null
                ? _db.JobReports
                    .FirstOrDefault(j => j.DispatchId == dispatch.DispatchId)
                : null;
            var payment = jobReport != null
                ? _db.Payments
                    .FirstOrDefault(p => p.JobId == jobReport.JobId)
                : null;

            ViewBag.Request = request;
            ViewBag.Inspection = inspection;
            ViewBag.Quotation = quotation;
            ViewBag.Dispatch = dispatch;
            ViewBag.JobReport = jobReport;
            ViewBag.Payment = payment;

            return View();
        }

        // ═══ DOWNLOAD INVOICE ═══
        public IActionResult Invoice(int id)
        {
            if (!IsCustomerLoggedIn()) return RedirectToAction("Login");

            var customerId = GetCustomerId();
            var payment = _db.Payments
                .Include(p => p.JobReport)
                    .ThenInclude(j => j.Dispatch)
                        .ThenInclude(d => d.Quotation)
                            .ThenInclude(q => q.InspectionReport)
                                .ThenInclude(i => i.ServiceRequest)
                                    .ThenInclude(s => s.Customer)
                .Include(p => p.JobReport)
                    .ThenInclude(j => j.Dispatch)
                        .ThenInclude(d => d.Worker1)
                .Include(p => p.JobReport)
                    .ThenInclude(j => j.Dispatch)
                        .ThenInclude(d => d.Worker2)
                .FirstOrDefault(p => p.PaymentId == id &&
                    p.JobReport.Dispatch.Quotation.InspectionReport
                        .ServiceRequest.CustomerId == customerId);

            if (payment == null) return NotFound();

            using var ms = new MemoryStream();
            var writer = new iText.Kernel.Pdf.PdfWriter(ms);
            var pdf = new iText.Kernel.Pdf.PdfDocument(writer);
            var doc = new iText.Layout.Document(pdf);

            var customer = payment.JobReport?.Dispatch?.Quotation?
                .InspectionReport?.ServiceRequest?.Customer;
            var category = payment.JobReport?.Dispatch?.Quotation?
                .InspectionReport?.ServiceRequest?.Category;

            doc.Add(new iText.Layout.Element.Paragraph("HSMS Invoice")
                .SetFontSize(24).SetBold());
            doc.Add(new iText.Layout.Element.Paragraph(
                payment.InvoiceNumber ?? "INV-000")
                .SetFontSize(14)
                .SetFontColor(iText.Kernel.Colors.ColorConstants.GRAY));
            doc.Add(new iText.Layout.Element.Paragraph(" "));

            doc.Add(new iText.Layout.Element.Paragraph(
                "Customer: " + (customer?.FullName ?? "—"))
                .SetFontSize(12));
            doc.Add(new iText.Layout.Element.Paragraph(
                "Phone: " + (customer?.PhoneNumber ?? "—"))
                .SetFontSize(12));
            doc.Add(new iText.Layout.Element.Paragraph(
                "Service: " + (category?.CategoryName ?? "—"))
                .SetFontSize(12));
            doc.Add(new iText.Layout.Element.Paragraph(
                "Date: " + payment.PaidAt?.ToString("yyyy-MM-dd"))
                .SetFontSize(12));
            doc.Add(new iText.Layout.Element.Paragraph(" "));

            doc.Add(new iText.Layout.Element.Paragraph(
                "Amount Paid: PKR " + payment.Amount.ToString("N0"))
                .SetFontSize(20).SetBold());
            doc.Add(new iText.Layout.Element.Paragraph(
                "Payment Method: " + payment.PaymentMethod)
                .SetFontSize(12));
            doc.Add(new iText.Layout.Element.Paragraph(
                "Warranty: " + payment.WarrantyDays + " days")
                .SetFontSize(12));
            doc.Add(new iText.Layout.Element.Paragraph(" "));
            doc.Add(new iText.Layout.Element.Paragraph(
                "Thank you for choosing HSMS!")
                .SetFontSize(12)
                .SetFontColor(iText.Kernel.Colors.ColorConstants.GRAY));

            doc.Close();

            return File(ms.ToArray(), "application/pdf",
                payment.InvoiceNumber + ".pdf");
        }

        // ═══ HELPERS ═══
        private bool IsCustomerLoggedIn()
        {
            return User.Identity?.IsAuthenticated == true &&
                User.HasClaim("Portal", "Customer");
        }

        private int GetCustomerId()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            return claim != null ? int.Parse(claim.Value) : 0;
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }
    }
}


// for now every features is in the same class we will see its architecture again 