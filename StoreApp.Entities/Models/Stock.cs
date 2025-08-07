namespace StoreApp.Entities.Models
{
    public class Stock
    {
        public Guid Id { get; set; }
        public Guid WarehouseId { get; set; }
        public Warehouse? Warehouse { get; set; }
        public Guid ProductId { get; set; }
        public Product? Product { get; set; }
        public decimal CurrentQuantity { get; set; }
        public ICollection<StockTransation> StockTransations { get; set; } = [];
    }
}
