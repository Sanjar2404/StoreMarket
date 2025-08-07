namespace StoreApp.Application.DTOs;

public record ProductDto
{
    public Guid Id { get; init; }
    public required string Name { get; init; }
    public string? Description { get; init; }
}

public record CreateProductDto
{
    public required string Name { get; init; }
    public string? Description { get; init; }
}

public record UpdateProductDto
{
    public required string Name { get; init; }
    public string? Description { get; init; }
} 