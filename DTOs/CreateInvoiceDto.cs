using InvoiceSystem.Enums;

namespace InvoiceSystem.DTOs
{
    public class CreateInvoiceDto
    {
        public Guid CustomerId { get; set; }
        public DateTimeOffset StartDate { get; set; }
        public DateTimeOffset EndDate { get; set; }
        public string? Comment { get; set; }
        public List<CreateInvoiceRowDto> Rows { get; set; } = new();
    }

    public class CreateInvoiceRowDto
    {
        public string Service { get; set; } = null!;
        public decimal Quantity { get; set; }
        public decimal Amount { get; set; }
    }
}