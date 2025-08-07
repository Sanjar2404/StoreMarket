using StoreApp.Entities.Models;

namespace StoreApp.Application.DTOs;

public record InvoiceDto
{
    public Guid Id { get; init; }
    public int Number { get; init; }
    public string? Note { get; init; }
    public DateTime CreatedAt { get; set; }
    public InvoiceType Type { get; init; }
    public InvoiceStatus Status { get; init; }
    public Guid CustomerId { get; init; }
    public CustomerDto? Customer { get; init; }
    public Guid WarehouseId { get; init; }
    public WarehouseDto? Warehouse { get; init; }
    public ICollection<InvoiceItemDto> Items { get; init; } = [];
}

public record CreateInvoiceDto
{
    public int Number { get; init; }
    public string? Note { get; init; }
    public InvoiceType Type { get; init; }
    public InvoiceStatus Status { get; init; }
    public Guid CustomerId { get; init; }
    public Guid WarehouseId { get; init; }
    public ICollection<CreateInvoiceItemDto> Items { get; init; } = [];
}

public record UpdateInvoiceDto
{
    public int Number { get; init; }
    public string? Note { get; init; }
    public InvoiceType Type { get; init; }
    public InvoiceStatus Status { get; init; }
    public Guid CustomerId { get; init; }
    public Guid WarehouseId { get; init; }
} 