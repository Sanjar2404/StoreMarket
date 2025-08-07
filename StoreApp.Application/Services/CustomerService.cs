using Microsoft.EntityFrameworkCore;
using StoreApp.Application.Data;
using StoreApp.Application.DTOs;
using StoreApp.Application.Services.Interfaces;
using StoreApp.Entities.Models;

namespace StoreApp.Application.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly IAppDbContext _context;

        public CustomerService(IAppDbContext context)
        {
            _context=context;
        }

        public async Task<CustomerDto> CreateCustomerAsync(CreateCustomerDto createCustomerDto)
        {
            var customer = new Customer
            {
                Id = Guid.NewGuid(),
                Type = createCustomerDto.Type,
                Name = createCustomerDto.Name,
                PhoneNumber = createCustomerDto.PhoneNumber,
                Balance = createCustomerDto.Balance,
                CreatedAt = createCustomerDto.CreatedAt,
                CompanyId = createCustomerDto.CompanyId
            };

            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();
            return MapToDto(customer);
        }

        public async Task<bool> DeleteCustomerAsync(Guid id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null) 
            { 
              return false;
            }
            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<CustomerDto>> GetAllCustomersAsync()
        {
            var customer = await _context.Customers.ToListAsync();
            return customer.Select(MapToDto);
        }

        public async Task<CustomerDto?> GetCustomerByIdAsync(Guid id)
        {
            var customer = await _context.Customers.FindAsync(id);
            return customer != null ? MapToDto(customer) : null;
        }

        public async Task<CustomerDto> UpdateCustomerAsync(Guid id, UpdateCustomerDto updateCustomerDto)
        {
            var existingCustomer = await _context.Customers.FindAsync(id);
            if (existingCustomer == null)
            {
                throw new ArgumentException($"Customer with id {id} not found");
            }
            existingCustomer.Type = updateCustomerDto.Type;
            existingCustomer.Name = updateCustomerDto.Name;
            existingCustomer.PhoneNumber = updateCustomerDto.PhoneNumber;
            existingCustomer.Balance = updateCustomerDto.Balance;
            existingCustomer.UpdatedAt = updateCustomerDto.UpdatedAt;
            existingCustomer.CompanyId = updateCustomerDto.CompanyId;

            await _context.SaveChangesAsync();
            return MapToDto(existingCustomer);

        }

        public async Task<IEnumerable<CustomerTransationDto>> GetCustomerTransactionsAsync(Guid customerId)
        {
            var customerTransactions = await _context.CustomerTransations
                .Include(ct => ct.Customer)
                .Include(ct => ct.Invoice)
                .Where(ct => ct.CustomerId == customerId)
                .ToListAsync();
            return customerTransactions.Select(MapTransactionToDto);
        }

        public async Task<CustomerTransationDto?> GetCustomerTransactionByIdAsync(Guid id)
        {
            var customerTransaction = await _context.CustomerTransations
                .Include(ct => ct.Customer)
                .Include(ct => ct.Invoice)
                .FirstOrDefaultAsync(ct => ct.Id == id);
            return customerTransaction != null ? MapTransactionToDto(customerTransaction) : null;
        }

        private static CustomerDto MapToDto(Customer customer)
        {
            return new CustomerDto
            {
                Id= customer.Id,
                Type = customer.Type,
                Name = customer.Name,
                PhoneNumber = customer.PhoneNumber,
                Balance = customer.Balance,
                CreatedAt = customer.CreatedAt,
                CompanyId = customer.CompanyId,
                UpdatedAt = customer.UpdatedAt,
            };
        }

        private static CustomerTransationDto MapTransactionToDto(CustomerTransation customerTransaction)
        {
            return new CustomerTransationDto
            {
                Id = customerTransaction.Id,
                CustomerId = customerTransaction.CustomerId,
                InvoiceId = customerTransaction.InvoiceId,
                Quantity = customerTransaction.Quantity,
                Customer = customerTransaction.Customer != null ? new CustomerDto
                {
                    Id = customerTransaction.Customer.Id,
                    Type = customerTransaction.Customer.Type,
                    Name = customerTransaction.Customer.Name,
                    PhoneNumber = customerTransaction.Customer.PhoneNumber,
                    Balance = customerTransaction.Customer.Balance,
                    CreatedAt = customerTransaction.Customer.CreatedAt,
                    UpdatedAt = customerTransaction.Customer.UpdatedAt,
                    CompanyId = customerTransaction.Customer.CompanyId
                } : null,
                Invoice = customerTransaction.Invoice != null ? new InvoiceDto
                {
                    Id = customerTransaction.Invoice.Id,
                    Number = customerTransaction.Invoice.Number,
                    Note = customerTransaction.Invoice.Note,
                    Type = customerTransaction.Invoice.Type,
                    Status = customerTransaction.Invoice.Status,
                    CustomerId = customerTransaction.Invoice.CustomerId,
                    Items = []
                } : null
            };
        }
    }
}
