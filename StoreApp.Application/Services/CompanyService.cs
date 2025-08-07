using Microsoft.EntityFrameworkCore;
using StoreApp.Application.Data;
using StoreApp.Application.DTOs;
using StoreApp.Application.Services.Interfaces;
using StoreApp.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreApp.Application.Services
{
    public class CompanyService : ICompanyService
    {
        private readonly IAppDbContext _context;

        public CompanyService(IAppDbContext context)
        {
            _context=context;
        }

        public async Task<CompanyDto> CreateCompanyAsync(CreateCompanyDto createCompanyDto)
        {
            var company = new Company
            {
                Id = Guid.NewGuid(),
                Name = createCompanyDto.Name,
                PhoneNumber = createCompanyDto.PhoneNumber,
                CreatedAt = createCompanyDto.CreatedAt

            };

            _context.Companies.Add(company);
            await _context.SaveChangesAsync();
            return MapToDto(company);
        }

        public async Task<bool> DeleteCompanyAsync(Guid id)
        {
            var company = await _context.Companies.FindAsync(id);
            if (company == null)
            {
                return false;
            }

            _context.Companies.Remove(company);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<CompanyDto>> GetAllCompaniesAsync()
        {
            var companies = await _context.Companies.ToListAsync();
            return companies.Select(MapToDto);
        }

        public async Task<CompanyDto?> GetCompanyByIdAsync(Guid id)
        {
            var company = await _context.Companies.FindAsync(id);
            return company != null ? MapToDto(company) : null;
        }

        public  async Task<CompanyDto> UpdateCompanyAsync(Guid id, UpdateCompanyDto updateCompanyDto)
        {
            var existingCompany = await _context.Companies.FindAsync(id);
            if (existingCompany == null)
            {
                throw new ArgumentException($"Company with id {id} not found");
            }

            existingCompany.Name = updateCompanyDto.Name;
            existingCompany.PhoneNumber = updateCompanyDto.PhoneNumber;
            



            await _context.SaveChangesAsync();
            return MapToDto(existingCompany);
        }

        private static CompanyDto MapToDto(Company company)
        {
            return new CompanyDto
            {
             Id = company.Id,
                Name = company.Name,
                PhoneNumber = company.PhoneNumber,
                CreatedAt = company.CreatedAt
            };
        }
    }
}
