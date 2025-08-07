using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreApp.Application.DTOs
{
    public record CompanyDto
    {
        public Guid Id { get; init; }
        public required string Name { get; init; }
        public string? PhoneNumber { get; init; }
        public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
       
    }

    public record CreateCompanyDto
    {
                public required string Name { get; init; }
        public string? PhoneNumber { get; init; }
        public DateTime CreatedAt { get; init; } = DateTime.UtcNow;

    }
    public record UpdateCompanyDto
    {
        public required string Name { get; init; }
        public string? PhoneNumber { get; init; }

    }

    }
