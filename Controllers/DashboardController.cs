using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InvoiceSystem.Data;
using InvoiceSystem.Enums;

namespace InvoiceSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("stats")]
        public async Task<IActionResult> GetStats()
        {
            var allInvoices = await _context.Invoices
                .Include(i => i.Rows)
                .Where(i => i.DeletedAt == null)
                .ToListAsync();

            var stats = new
            {
                TotalInvoices = allInvoices.Count,

                TotalRevenue = allInvoices
                    .Where(i => i.Status == InvoiceStatus.Paid)
                    .Sum(i => i.Rows.Sum(r => r.Quantity * r.Amount)),

                PendingAmount = allInvoices
                    .Where(i => i.Status == InvoiceStatus.Sent || i.Status == InvoiceStatus.Received)
                    .Sum(i => i.Rows.Sum(r => r.Quantity * r.Amount)),

                StatusCounts = allInvoices
                    .GroupBy(i => i.Status)
                    .Select(g => new { Status = g.Key.ToString(), Count = g.Count() })
            };

            return Ok(stats);
        }
    }
}