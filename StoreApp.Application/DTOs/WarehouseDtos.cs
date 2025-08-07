namespace StoreApp.Application.DTOs;

public record WarehouseDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
}

public record CreateWarehouseDto
{
    public string Name { get; init; } = string.Empty;
}

public record UpdateWarehouseDto
{
    public string Name { get; init; } = string.Empty;
} 