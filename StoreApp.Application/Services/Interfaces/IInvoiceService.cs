using StoreApp.Application.DTOs;

namespace StoreApp.Application.Services.Interfaces;

public interface IInvoiceService
{
    Task<IEnumerable<InvoiceDto>> GetAllInvoicesAsync();
    Task<PagedResultDto<InvoiceDto>> GetInvoicesPagedAsync(int pageNumber, int pageSize);
    Task<InvoiceDto?> GetInvoiceByIdAsync(Guid id);
    Task<Guid> CreateInvoiceAsync(CreateInvoiceDto createInvoiceDto);
    Task<InvoiceDto> UpdateInvoiceAsync(Guid id, UpdateInvoiceDto updateInvoiceDto);
    Task<bool> DeleteInvoiceAsync(Guid id);
} 