namespace StoreApp.Entities.Models
{
    public class StockTransation
    {
        public Guid Id { get; set; }
        public Guid StockId { get; set; }
        public Guid InvoiceId { get; set; }
        public Invoice? Invoice { get; set; }
        public Stock? Stock { get; set; }
        public decimal Quantity { get; set; }
    }
}
