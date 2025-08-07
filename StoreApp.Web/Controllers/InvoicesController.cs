using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StoreApp.Application.DTOs;
using StoreApp.Application.Services.Interfaces;

namespace StoreApp.Web.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class InvoicesController : ControllerBase
{
    private readonly IInvoiceService _invoiceService;

    public InvoicesController(IInvoiceService invoiceService)
    {
        _invoiceService = invoiceService;
    }

    /// <summary>
    /// Get all invoices
    /// </summary>
    /// <returns>List of all invoices</returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<InvoiceDto>>> GetAll()
    {
        var invoices = await _invoiceService.GetAllInvoicesAsync();
        return Ok(invoices);
    }

    /// <summary>
    /// Get invoices with paging
    /// </summary>
    /// <param name="pageNumber">Page number (default: 1)</param>
    /// <param name="pageSize">Page size (default: 10)</param>
    /// <returns>Paged list of invoices</returns>
    [HttpGet("paged")]
    public async Task<ActionResult<PagedResultDto<InvoiceDto>>> GetPaged(
        [FromQuery] int pageNumber = 1, 
        [FromQuery] int pageSize = 10)
    {
        if (pageNumber < 1)
            return BadRequest("Page number must be greater than 0");
        
        if (pageSize < 1 || pageSize > 100)
            return BadRequest("Page size must be between 1 and 100");

        var pagedInvoices = await _invoiceService.GetInvoicesPagedAsync(pageNumber, pageSize);
        return Ok(pagedInvoices);
    }

    /// <summary>
    /// Get an invoice by id
    /// </summary>
    /// <param name="id">Invoice id</param>
    /// <returns>Invoice if found, NotFound if not found</returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<InvoiceDto>> Get(Guid id)
    {
        var invoice = await _invoiceService.GetInvoiceByIdAsync(id);
        if (invoice == null)
        {
            return NotFound();
        }
        return Ok(invoice);
    }

    /// <summary>
    /// Create a new invoice
    /// </summary>
    /// <param name="createInvoiceDto">Invoice data to create</param>
    /// <returns>Created invoice</returns>
    [HttpPost]
    public async Task<ActionResult> Create(CreateInvoiceDto createInvoiceDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var Id = await _invoiceService.CreateInvoiceAsync(createInvoiceDto);
        return Ok(Id);
    }

    /// <summary>
    /// Delete an invoice
    /// </summary>
    /// <param name="id">Invoice id</param>
    /// <returns>NoContent if deleted, NotFound if not found</returns>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await _invoiceService.DeleteInvoiceAsync(id);
        if (!deleted)
        {
            return NotFound();
        }
        return NoContent();
    }
} 