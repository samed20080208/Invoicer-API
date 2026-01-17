using InvoiceSystem.Enums;

namespace InvoiceSystem.Models
{
    public class Invoice
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid CustomerId { get; set; }
        public DateTimeOffset StartDate { get; set; }
        public DateTimeOffset EndDate { get; set; }

        public List<InvoiceRow> Rows { get; set; } = new();

        public decimal TotalSum => Rows?.Sum(r => r.Sum) ?? 0;

        public string? Comment { get; set; }
        public InvoiceStatus Status { get; set; } = InvoiceStatus.Created;

        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset? DeletedAt { get; set; }
    }
}