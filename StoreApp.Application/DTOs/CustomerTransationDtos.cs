namespace StoreApp.Application.DTOs;

public record CustomerTransationDto
{
    public Guid Id { get; init; }
    public Guid CustomerId { get; init; }
    public Guid InvoiceId { get; init; }
    public decimal Quantity { get; init; }
    public CustomerDto? Customer { get; init; }
    public InvoiceDto? Invoice { get; init; }
}

public record CreateCustomerTransationDto
{
    public Guid CustomerId { get; init; }
    public Guid InvoiceId { get; init; }
    public decimal Quantity { get; init; }
}

public record UpdateCustomerTransationDto
{
    public Guid CustomerId { get; init; }
    public Guid InvoiceId { get; init; }
    public decimal Quantity { get; init; }
} 