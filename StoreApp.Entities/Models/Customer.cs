
namespace StoreApp.Entities.Models
{
    public class Customer
    {
        public Guid Id { get; set; }

        public string? Type { get; set; }

        public required string Name { get; set; }

        public string? PhoneNumber { get; set; }

        public decimal Balance { get; set; } = 0;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public Guid? CompanyId { get; set; }
        public Company? Company { get; set; }
        public ICollection<CustomerTransation> CustomerTransations { get; set; } = [];
    }

}
