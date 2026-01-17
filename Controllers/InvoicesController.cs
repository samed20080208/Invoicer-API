using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InvoiceSystem.Data;
using InvoiceSystem.Models;
using InvoiceSystem.DTOs;
using InvoiceSystem.Enums;

namespace InvoiceSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvoicesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public InvoicesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreateInvoice(CreateInvoiceDto dto)
        {
            var invoice = new Invoice
            {
                CustomerId = dto.CustomerId,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                Comment = dto.Comment,
                Status = InvoiceStatus.Created,
                Rows = dto.Rows.Select(r => new InvoiceRow
                {
                    Service = r.Service,
                    Quantity = r.Quantity,
                    Amount = r.Amount
                }).ToList()
            };

            _context.Invoices.Add(invoice);
            await _context.SaveChangesAsync();

            return Ok(invoice);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> EditInvoice(Guid id, CreateInvoiceDto dto)
        {
            var invoice = await _context.Invoices
                .Include(i => i.Rows)
                .FirstOrDefaultAsync(i => i.Id == id && i.DeletedAt == null);

            if (invoice == null) return NotFound();

            if (invoice.Status != InvoiceStatus.Created)
            {
                return BadRequest("Yalnız 'Created' statusunda olan invoyslar redaktə edilə bilər.");
            }

            invoice.CustomerId = dto.CustomerId;
            invoice.StartDate = dto.StartDate;
            invoice.EndDate = dto.EndDate;
            invoice.Comment = dto.Comment;

            _context.InvoiceRows.RemoveRange(invoice.Rows);
            invoice.Rows = dto.Rows.Select(r => new InvoiceRow
            {
                Service = r.Service,
                Quantity = r.Quantity,
                Amount = r.Amount
            }).ToList();

            await _context.SaveChangesAsync();
            return Ok(invoice);
        }

        [HttpPatch("{id}/status")]
        public async Task<IActionResult> ChangeStatus(Guid id, [FromBody] InvoiceStatus status)
        {
            var invoice = await _context.Invoices.FirstOrDefaultAsync(i => i.Id == id && i.DeletedAt == null);
            if (invoice == null) return NotFound();

            invoice.Status = status;

            await _context.SaveChangesAsync();
            return Ok(invoice);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> HardDeleteInvoice(Guid id)
        {
            var invoice = await _context.Invoices.FirstOrDefaultAsync(i => i.Id == id);
            if (invoice == null) return NotFound();

            if (invoice.Status != InvoiceStatus.Created)
            {
                return BadRequest("Yalnız 'Created' statusunda olan invoysları tam silmək olar.");
            }

            _context.Invoices.Remove(invoice);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}/archive")]
        public async Task<IActionResult> ArchiveInvoice(Guid id)
        {
            var invoice = await _context.Invoices.FirstOrDefaultAsync(i => i.Id == id);
            if (invoice == null) return NotFound();

            invoice.DeletedAt = DateTimeOffset.UtcNow;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpGet]
        public async Task<IActionResult> GetInvoices(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] InvoiceStatus? status = null,
            [FromQuery] Guid? customerId = null,
            [FromQuery] string sortBy = "CreatedAt",
            [FromQuery] bool isDescending = true)
        {
            var query = _context.Invoices
                .Include(i => i.Rows)
                .Where(i => i.DeletedAt == null)
                .AsQueryable();

            if (status.HasValue) query = query.Where(i => i.Status == status.Value);
            if (customerId.HasValue) query = query.Where(i => i.CustomerId == customerId.Value);

            query = sortBy.ToLower() switch
            {
                "totalsum" => isDescending
                    ? query.OrderByDescending(i => i.Rows.Sum(r => r.Quantity * r.Amount))
                    : query.OrderBy(i => i.Rows.Sum(r => r.Quantity * r.Amount)),
                "startdate" => isDescending
                    ? query.OrderByDescending(i => i.StartDate)
                    : query.OrderBy(i => i.StartDate),
                _ => isDescending
                    ? query.OrderByDescending(i => i.CreatedAt)
                    : query.OrderBy(i => i.CreatedAt)
            };

            var totalCount = await query.CountAsync();
            var invoices = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Ok(new { TotalCount = totalCount, Page = page, PageSize = pageSize, Data = invoices });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetInvoiceById(Guid id)
        {
            var invoice = await _context.Invoices
                .Include(i => i.Rows)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (invoice == null) return NotFound();

            return Ok(invoice);
        }
    }
}