namespace StoreApp.Application.DTOs;

public record StockTransationDto
{
    public Guid Id { get; init; }
    public Guid StockId { get; init; }
    public Guid InvoiceId { get; init; }
    public decimal Quantity { get; init; }
    public TransactionItemDto? Stock { get; init; }
    public TransactionItemDto? Invoice { get; init; }
}

public record CreateStockTransationDto
{
    public Guid StockId { get; init; }
    public Guid InvoiceId { get; init; }
    public decimal Quantity { get; init; }
}

public record UpdateStockTransationDto
{
    public Guid StockId { get; init; }
    public Guid InvoiceId { get; init; }
    public decimal Quantity { get; init; }
} 