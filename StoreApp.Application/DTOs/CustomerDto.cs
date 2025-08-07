namespace StoreApp.Application.DTOs
{
    public record CustomerDto
    {
        public Guid Id { get; init; }
        public string? Type { get; init; }
        public required string Name { get; init; }
        public string? PhoneNumber { get; init; }
        public decimal Balance { get; init; } = 0;
        public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; init; } = DateTime.UtcNow;
        public Guid? CompanyId { get; init; }
    }

    public record CreateCustomerDto
    {
        public string? Type { get; init; }
        public required string Name { get; init; }
        public string? PhoneNumber { get; init; }
        public decimal Balance { get; init; } = 0;
        public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
       
        public Guid? CompanyId { get; init; }
    }

    public record UpdateCustomerDto
    {
        public string? Type { get; init; }
        public required string Name { get; init; }
        public string? PhoneNumber { get; init; }
        public decimal Balance { get; init; } = 0;
       
        public DateTime UpdatedAt { get; init; } = DateTime.UtcNow;
        public Guid? CompanyId { get; init; }
    }
}