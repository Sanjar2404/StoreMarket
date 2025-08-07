
namespace StoreApp.Entities.Models
{
    public class CustomerTransation
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public Guid InvoiceId { get; set; }
        public Invoice? Invoice { get; set; }
        public Customer? Customer { get; set; }
        public decimal Quantity { get; set; }
    }

}
