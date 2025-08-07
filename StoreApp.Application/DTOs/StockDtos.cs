namespace StoreApp.Application.DTOs;

public record StockDto
{
    public Guid Id { get; init; }
    public Guid WarehouseId { get; init; }
    public Guid ProductId { get; init; }
    public decimal CurrentQuantity { get; init; }
    public WarehouseDto? Warehouse { get; init; }
    public ProductDto? Product { get; init; }
}

public record CreateStockDto
{
    public Guid WarehouseId { get; init; }
    public Guid ProductId { get; init; }
    public decimal CurrentQuantity { get; init; }
}

public record UpdateStockDto
{
    public Guid WarehouseId { get; init; }
    public Guid ProductId { get; init; }
    public decimal CurrentQuantity { get; init; }
} 