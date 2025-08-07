
namespace StoreApp.Entities.Models
{
    public class Invoice
    {
        public Guid Id { get; set; }
        public required int Number { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? Note { get; set; }
        public InvoiceType Type { get; set; }
        public InvoiceStatus Status { get; set; }
        public Guid CustomerId { get; set; }
        public Customer? Customer { get; set; }
        public Guid WarehouseId { get; set; }
        public Warehouse? Warehouse { get; set; }
        public ICollection<InvoiceItem> Items { get; set; } = [];
    }
}
