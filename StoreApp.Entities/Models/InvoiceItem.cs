
namespace StoreApp.Entities.Models
{
    public class InvoiceItem
    {
        public Guid Id { get; set; }
        public required Guid ProductId { get; set; }
        public decimal Price { get; set; }
        public decimal Quantity { get; set; }
        public Guid InvoiceId { get; set; }
        public Invoice? Invoice { get; set; }
        public Product? Product { get; set; }
    }
}
