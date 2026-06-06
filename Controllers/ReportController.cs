using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HSMS.Data;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using iText.Kernel.Colors;

namespace HSMS.Controllers
{
    public class ReportController : Controller
    {
        private readonly AppDbContext _db;
        public ReportController(AppDbContext db) { _db = db; }

        public IActionResult Index()
        {
            ViewData["Title"] = "Reports";
            ViewData["Subtitle"] = "10 business-level PDF reports";
            ViewData["ActivePage"] = "Reports";
            return View();
        }

        private void AddTitle(Document doc, string text)
        {
            var p = new Paragraph(text);
            p.SetFontSize(20);
            p.SetBold();
            doc.Add(p);
        }

        private void AddSubtitle(Document doc, string text)
        {
            var p = new Paragraph(text);
            p.SetFontSize(10);
            doc.Add(p);
        }

        private void AddHeaderCell(Table table, string text)
        {
            var p = new Paragraph(text);
            p.SetBold();
            var cell = new Cell();
            cell.Add(p);
            cell.SetBackgroundColor(ColorConstants.LIGHT_GRAY);
            table.AddHeaderCell(cell);
        }

        public IActionResult CustomerReport()
        {
            var customers = _db.Customers.ToList();
            using var ms = new MemoryStream();
            var writer = new PdfWriter(ms);
            var pdf = new PdfDocument(writer);
            var doc = new Document(pdf);

            AddTitle(doc, "HSMS — Customer Report");
            AddSubtitle(doc, "Generated: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
            doc.Add(new Paragraph(" "));

            var table = new Table(5).UseAllAvailableWidth();
            foreach (var h in new[] { "ID", "Name", "Phone", "City", "Registered" })
                AddHeaderCell(table, h);

            foreach (var c in customers)
            {
                table.AddCell("C-" + c.CustomerId.ToString().PadLeft(3, '0'));
                table.AddCell(c.FullName ?? "—");
                table.AddCell(c.PhoneNumber ?? "—");
                table.AddCell(c.City ?? "—");
                table.AddCell(c.CreatedAt.ToString("yyyy-MM-dd"));
            }

            doc.Add(table);
            doc.Close();
            return File(ms.ToArray(), "application/pdf", "Customer_Report.pdf");
        }

        public IActionResult WorkerReport()
        {
            var workers = _db.Workers.ToList();
            using var ms = new MemoryStream();
            var writer = new PdfWriter(ms);
            var pdf = new PdfDocument(writer);
            var doc = new Document(pdf);

            AddTitle(doc, "HSMS — Worker Performance Report");
            AddSubtitle(doc, "Generated: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
            doc.Add(new Paragraph(" "));

            var table = new Table(4).UseAllAvailableWidth();
            foreach (var h in new[] { "ID", "Name", "Specialization", "Availability" })
                AddHeaderCell(table, h);

            foreach (var w in workers)
            {
                table.AddCell("W-" + w.WorkerId.ToString().PadLeft(3, '0'));
                table.AddCell(w.FullName ?? "—");
                table.AddCell(w.Specialization ?? "—");
                table.AddCell(w.IsAvailable ? "Available" : "On Job");
            }

            doc.Add(table);
            doc.Close();
            return File(ms.ToArray(), "application/pdf", "Worker_Report.pdf");
        }

        public IActionResult ServiceRequestReport()
        {
            var requests = _db.ServiceRequests
                .Include(r => r.Customer)
                .Include(r => r.Category)
                .ToList();

            using var ms = new MemoryStream();
            var writer = new PdfWriter(ms);
            var pdf = new PdfDocument(writer);
            var doc = new Document(pdf);

            AddTitle(doc, "HSMS — Service Requests Report");
            AddSubtitle(doc, "Generated: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
            doc.Add(new Paragraph(" "));

            var table = new Table(5).UseAllAvailableWidth();
            foreach (var h in new[] { "ID", "Customer", "Category", "Status", "Date" })
                AddHeaderCell(table, h);

            foreach (var r in requests)
            {
                table.AddCell("REQ-" + r.RequestId.ToString().PadLeft(4, '0'));
                table.AddCell(r.Customer?.FullName ?? "—");
                table.AddCell(r.Category?.CategoryName ?? "—");
                table.AddCell(r.Status ?? "—");
                table.AddCell(r.RequestDate.ToString("yyyy-MM-dd"));
            }

            doc.Add(table);
            doc.Close();
            return File(ms.ToArray(), "application/pdf", "ServiceRequest_Report.pdf");
        }

        public IActionResult InspectionReport()
        {
            var reports = _db.InspectionReports
                .Include(r => r.Inspector1)
                .Include(r => r.Inspector2)
                .ToList();

            using var ms = new MemoryStream();
            var writer = new PdfWriter(ms);
            var pdf = new PdfDocument(writer);
            var doc = new Document(pdf);

            AddTitle(doc, "HSMS — Inspection Report");
            AddSubtitle(doc, "Generated: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
            doc.Add(new Paragraph(" "));

            var table = new Table(5).UseAllAvailableWidth();
            foreach (var h in new[] { "ID", "Inspector 1", "Inspector 2", "Severity", "Date" })
                AddHeaderCell(table, h);

            foreach (var r in reports)
            {
                table.AddCell("INS-" + r.InspectionId.ToString().PadLeft(4, '0'));
                table.AddCell(r.Inspector1?.FullName ?? "—");
                table.AddCell(r.Inspector2?.FullName ?? "—");
                table.AddCell(r.Severity ?? "—");
                table.AddCell(r.InspectionDate.ToString("yyyy-MM-dd"));
            }

            doc.Add(table);
            doc.Close();
            return File(ms.ToArray(), "application/pdf", "Inspection_Report.pdf");
        }

        public IActionResult QuotationReport()
        {
            var quotations = _db.Quotations.ToList();
            using var ms = new MemoryStream();
            var writer = new PdfWriter(ms);
            var pdf = new PdfDocument(writer);
            var doc = new Document(pdf);

            AddTitle(doc, "HSMS — Quotation Report");
            AddSubtitle(doc, "Generated: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
            doc.Add(new Paragraph(" "));

            var table = new Table(4).UseAllAvailableWidth();
            foreach (var h in new[] { "ID", "Estimated Cost", "Hours", "Approval" })
                AddHeaderCell(table, h);

            foreach (var q in quotations)
            {
                table.AddCell("QT-" + q.QuotationId.ToString().PadLeft(4, '0'));
                table.AddCell("PKR " + q.EstimatedCost.ToString("N0"));
                table.AddCell(q.EstimatedTimeHours + " hrs");
                table.AddCell(q.CustomerApproval ?? "—");
            }

            doc.Add(table);
            doc.Close();
            return File(ms.ToArray(), "application/pdf", "Quotation_Report.pdf");
        }

        public IActionResult PaymentReport()
        {
            var payments = _db.Payments.ToList();
            using var ms = new MemoryStream();
            var writer = new PdfWriter(ms);
            var pdf = new PdfDocument(writer);
            var doc = new Document(pdf);

            AddTitle(doc, "HSMS — Payment Report");
            AddSubtitle(doc, "Generated: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm"));

            var totalPara = new Paragraph("Total Revenue: PKR " + payments.Sum(p => p.Amount).ToString("N0"));
            totalPara.SetFontSize(14);
            totalPara.SetBold();
            doc.Add(totalPara);
            doc.Add(new Paragraph(" "));

            var table = new Table(5).UseAllAvailableWidth();
            foreach (var h in new[] { "Invoice", "Amount", "Method", "Status", "Date" })
                AddHeaderCell(table, h);

            foreach (var p in payments)
            {
                table.AddCell(p.InvoiceNumber ?? "—");
                table.AddCell("PKR " + p.Amount.ToString("N0"));
                table.AddCell(p.PaymentMethod ?? "—");
                table.AddCell(p.PaymentStatus ?? "—");
                table.AddCell(p.PaidAt?.ToString("yyyy-MM-dd") ?? "—");
            }

            doc.Add(table);
            doc.Close();
            return File(ms.ToArray(), "application/pdf", "Payment_Report.pdf");
        }

        public IActionResult DispatchReport()
        {
            var dispatches = _db.Dispatches
                .Include(d => d.Worker1)
                .Include(d => d.Worker2)
                .ToList();

            using var ms = new MemoryStream();
            var writer = new PdfWriter(ms);
            var pdf = new PdfDocument(writer);
            var doc = new Document(pdf);

            AddTitle(doc, "HSMS — Dispatch Report");
            AddSubtitle(doc, "Generated: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
            doc.Add(new Paragraph(" "));

            var table = new Table(5).UseAllAvailableWidth();
            foreach (var h in new[] { "ID", "Worker 1", "Worker 2", "Date", "Status" })
                AddHeaderCell(table, h);

            foreach (var d in dispatches)
            {
                table.AddCell("DS-" + d.DispatchId.ToString().PadLeft(3, '0'));
                table.AddCell(d.Worker1?.FullName ?? "—");
                table.AddCell(d.Worker2?.FullName ?? "—");
                table.AddCell(d.ScheduledDate.ToString("yyyy-MM-dd"));
                table.AddCell(d.DispatchStatus ?? "—");
            }

            doc.Add(table);
            doc.Close();
            return File(ms.ToArray(), "application/pdf", "Dispatch_Report.pdf");
        }

        public IActionResult FollowUpReport()
        {
            var followups = _db.FollowUps
                .Include(f => f.Payment)
                .ToList();

            using var ms = new MemoryStream();
            var writer = new PdfWriter(ms);
            var pdf = new PdfDocument(writer);
            var doc = new Document(pdf);

            AddTitle(doc, "HSMS — After-Service Follow-up Report");
            AddSubtitle(doc, "Generated: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
            doc.Add(new Paragraph(" "));

            var table = new Table(4).UseAllAvailableWidth();
            foreach (var h in new[] { "ID", "Invoice", "Satisfaction", "Complaint" })
                AddHeaderCell(table, h);

            foreach (var f in followups)
            {
                table.AddCell("FU-" + f.FollowUpId.ToString().PadLeft(3, '0'));
                table.AddCell(f.Payment?.InvoiceNumber ?? "—");
                table.AddCell(f.CustomerSatisfaction ?? "—");
                table.AddCell(f.ComplaintRaised ? "Yes" : "No");
            }

            doc.Add(table);
            doc.Close();
            return File(ms.ToArray(), "application/pdf", "FollowUp_Report.pdf");
        }

        public IActionResult ProcurementReport()
        {
            var procurements = _db.Procurements.ToList();
            using var ms = new MemoryStream();
            var writer = new PdfWriter(ms);
            var pdf = new PdfDocument(writer);
            var doc = new Document(pdf);

            AddTitle(doc, "HSMS — Procurement Report");
            AddSubtitle(doc, "Generated: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
            doc.Add(new Paragraph(" "));

            var table = new Table(5).UseAllAvailableWidth();
            foreach (var h in new[] { "ID", "Material", "Qty", "Unit", "Cost (PKR)" })
                AddHeaderCell(table, h);

            foreach (var p in procurements)
            {
                table.AddCell("PR-" + p.ProcurementId.ToString().PadLeft(3, '0'));
                table.AddCell(p.MaterialName ?? "—");
                table.AddCell(p.Quantity.ToString());
                table.AddCell(p.Unit ?? "—");
                table.AddCell(p.PurchaseCost.ToString("N0"));
            }

            doc.Add(table);
            doc.Close();
            return File(ms.ToArray(), "application/pdf", "Procurement_Report.pdf");
        }

        public IActionResult JobReport()
        {
            var jobs = _db.JobReports.ToList();
            using var ms = new MemoryStream();
            var writer = new PdfWriter(ms);
            var pdf = new PdfDocument(writer);
            var doc = new Document(pdf);

            AddTitle(doc, "HSMS — Job Execution Report");
            AddSubtitle(doc, "Generated: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
            doc.Add(new Paragraph(" "));

            var table = new Table(5).UseAllAvailableWidth();
            foreach (var h in new[] { "ID", "Work Done", "Time (min)", "QC Method", "QC Result" })
                AddHeaderCell(table, h);

            foreach (var j in jobs)
            {
                var workDone = j.WorkDone ?? "—";
                table.AddCell("JOB-" + j.JobId.ToString().PadLeft(4, '0'));
                table.AddCell(workDone.Length > 50 ? workDone.Substring(0, 50) + "..." : workDone);
                table.AddCell(j.TimeTakenMinutes.ToString());
                table.AddCell(j.QcMethod ?? "—");
                table.AddCell(j.QcResult ?? "—");
            }

            doc.Add(table);
            doc.Close();
            return File(ms.ToArray(), "application/pdf", "JobReport.pdf");
        }
    }
}