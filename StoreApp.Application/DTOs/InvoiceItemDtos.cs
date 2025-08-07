namespace StoreApp.Application.DTOs;

public record InvoiceItemDto
{
    public Guid Id { get; init; }
    public Guid ProductId { get; init; }
    public decimal Price { get; init; }
    public decimal Quantity { get; init; }
    public Guid InvoiceId { get; init; }
    public ProductDto? Product { get; init; }
}

public record CreateInvoiceItemDto
{
    public Guid ProductId { get; init; }
    public decimal Price { get; init; }
    public decimal Quantity { get; init; }
}

public record UpdateInvoiceItemDto
{
    public Guid ProductId { get; init; }
    public decimal Price { get; init; }
    public decimal Quantity { get; init; }
} 