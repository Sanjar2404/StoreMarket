using StoreApp.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreApp.Application.Services.Interfaces
{
    public interface ICustomerService
    {
        Task<IEnumerable<CustomerDto>> GetAllCustomersAsync();
        Task<CustomerDto?> GetCustomerByIdAsync(Guid id);
        Task<CustomerDto> CreateCustomerAsync(CreateCustomerDto createCustomerDto);
        Task<CustomerDto> UpdateCustomerAsync(Guid id, UpdateCustomerDto updateCustomerDto);
        Task<bool> DeleteCustomerAsync(Guid id);
        Task<IEnumerable<CustomerTransationDto>> GetCustomerTransactionsAsync(Guid customerId);
        Task<CustomerTransationDto?> GetCustomerTransactionByIdAsync(Guid id);
    }
}
