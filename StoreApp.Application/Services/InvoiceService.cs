using Microsoft.EntityFrameworkCore;
using StoreApp.Application.Data;
using StoreApp.Application.DTOs;
using StoreApp.Application.Services.Interfaces;
using StoreApp.Entities.Models;

namespace StoreApp.Application.Services;

public class InvoiceService : IInvoiceService
{
    private readonly IAppDbContext _context;

    public InvoiceService(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<InvoiceDto>> GetAllInvoicesAsync()
    {
        var invoices = await _context.Invoices
            .Include(i => i.Customer)
            .Include(i => i.Warehouse)
            .Include(i => i.Items)
            .ThenInclude(i => i.Product)
            .ToListAsync();
        return invoices.Select(MapToDto);
    }

    public async Task<PagedResultDto<InvoiceDto>> GetInvoicesPagedAsync(int pageNumber, int pageSize)
    {
        var totalCount = await _context.Invoices.CountAsync();
        var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);
        
        var invoices = await _context.Invoices
            .Include(i => i.Customer)
            .Include(i => i.Warehouse)
            .Include(i => i.Items)
            .ThenInclude(i => i.Product)
            .OrderByDescending(i => i.Number)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var invoiceDtos = invoices.Select(MapToDto);

        return new PagedResultDto<InvoiceDto>
        {
            Items = invoiceDtos,
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalPages = totalPages
        };
    }

    public async Task<InvoiceDto?> GetInvoiceByIdAsync(Guid id)
    {
        var invoice = await _context.Invoices
            .Include(i => i.Customer)
            .Include(i => i.Warehouse)
            .Include(i => i.Items)
            .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(i => i.Id == id);
        return invoice != null ? MapToDto(invoice) : null;
    }

    public async Task<Guid> CreateInvoiceAsync(CreateInvoiceDto createInvoiceDto)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var invoice = new Invoice
            {
                Id = Guid.NewGuid(),
                Number = createInvoiceDto.Number,
                Note = createInvoiceDto.Note,
                Type = createInvoiceDto.Type,
                Status = createInvoiceDto.Status,
                CustomerId = createInvoiceDto.CustomerId,
                WarehouseId = createInvoiceDto.WarehouseId
            };

            _context.Invoices.Add(invoice);

            // Add invoice items if provided
            if (createInvoiceDto.Items != null && createInvoiceDto.Items.Any())
            {
                foreach (var itemDto in createInvoiceDto.Items)
                {
                    var invoiceItem = new InvoiceItem
                    {
                        Id = Guid.NewGuid(),
                        ProductId = itemDto.ProductId,
                        Price = itemDto.Price,
                        Quantity = itemDto.Quantity,
                        InvoiceId = invoice.Id
                    };
                    _context.InvoiceItems.Add(invoiceItem);
                }
            }

            // Add transactions based on invoice type
            await AddTransactionsAsync(invoice, createInvoiceDto.Items);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            return invoice.Id;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    private async Task AddTransactionsAsync(Invoice invoice, IEnumerable<CreateInvoiceItemDto>? items)
    {
        if (items == null || !items.Any())
            return;

        var customer = await _context.Customers.FindAsync(invoice.CustomerId);
        if (customer == null)
            throw new ArgumentException($"Customer with id {invoice.CustomerId} not found");

        foreach (var item in items)
        {
            // Find stock for the product in the warehouse
            var stock = await _context.Stocks
                .FirstOrDefaultAsync(s => s.ProductId == item.ProductId && s.WarehouseId == invoice.WarehouseId);

            if (stock == null)
                throw new ArgumentException($"Stock not found for Product {item.ProductId} in Warehouse {invoice.WarehouseId}");

            // Validate stock quantity for sales
            if (invoice.Type == InvoiceType.Sale && stock.CurrentQuantity < item.Quantity)
            {
                throw new InvalidOperationException($"Insufficient stock for Product {item.ProductId}. Available: {stock.CurrentQuantity}, Requested: {item.Quantity}");
            }

            // Add Customer Transaction
            var customerTransaction = new CustomerTransation
            {
                Id = Guid.NewGuid(),
                CustomerId = invoice.CustomerId,
                InvoiceId = invoice.Id,
                Quantity = item.Quantity * item.Price // Total amount for this item
            };
            _context.CustomerTransations.Add(customerTransaction);

            // Update customer balance based on invoice type
            if (invoice.Type == InvoiceType.Sale)
            {
                customer.Balance += customerTransaction.Quantity; // Customer owes money
            }
            else if (invoice.Type == InvoiceType.Income)
            {
                customer.Balance -= customerTransaction.Quantity; // Customer pays money
            }

            // Add Stock Transaction
            var stockTransaction = new StockTransation
            {
                Id = Guid.NewGuid(),
                StockId = stock.Id,
                InvoiceId = invoice.Id,
                Quantity = invoice.Type == InvoiceType.Sale ? -item.Quantity : item.Quantity // Negative for sales (outgoing), positive for income (incoming)
            };
            _context.StockTransations.Add(stockTransaction);

            // Update stock quantity
            stock.CurrentQuantity += stockTransaction.Quantity;
        }
    }

    public async Task<InvoiceDto> UpdateInvoiceAsync(Guid id, UpdateInvoiceDto updateInvoiceDto)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var existingInvoice = await _context.Invoices
                .Include(i => i.Items)
                .FirstOrDefaultAsync(i => i.Id == id);
            
            if (existingInvoice == null)
            {
                throw new ArgumentException($"Invoice with id {id} not found");
            }

            // Store old values for transaction reversal
            var oldType = existingInvoice.Type;
            var oldItems = existingInvoice.Items?.ToList() ?? [];

            // Reverse previous transactions if they exist
            await ReverseTransactionsAsync(existingInvoice.Id);

            existingInvoice.Number = updateInvoiceDto.Number;
            existingInvoice.Note = updateInvoiceDto.Note;
            existingInvoice.Type = updateInvoiceDto.Type;
            existingInvoice.Status = updateInvoiceDto.Status;
            existingInvoice.CustomerId = updateInvoiceDto.CustomerId;
            existingInvoice.WarehouseId = updateInvoiceDto.WarehouseId;

            await _context.SaveChangesAsync();

            // Add new transactions based on updated invoice
            // Use the stored old items since we need to create transactions for existing items
            var updatedItems = oldItems.Select(item => new CreateInvoiceItemDto
            {
                ProductId = item.ProductId,
                Price = item.Price,
                Quantity = item.Quantity
            }).ToList();

            await AddTransactionsAsync(existingInvoice, updatedItems);

            await transaction.CommitAsync();
            return MapToDto(existingInvoice);
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    private async Task ReverseTransactionsAsync(Guid invoiceId)
    {
        // Get existing customer transactions
        var customerTransactions = await _context.CustomerTransations
            .Where(ct => ct.InvoiceId == invoiceId)
            .ToListAsync();

        // Get existing stock transactions
        var stockTransactions = await _context.StockTransations
            .Where(st => st.InvoiceId == invoiceId)
            .ToListAsync();

        // Reverse customer transactions
        foreach (var transaction in customerTransactions)
        {
            var customer = await _context.Customers.FindAsync(transaction.CustomerId);
            if (customer != null)
            {
                // Reverse the balance change
                customer.Balance -= transaction.Quantity;
            }
        }

        // Reverse stock transactions
        foreach (var transaction in stockTransactions)
        {
            var stock = await _context.Stocks.FindAsync(transaction.StockId);
            if (stock != null)
            {
                // Reverse the quantity change
                stock.CurrentQuantity -= transaction.Quantity;
            }
        }

        // Remove old transactions
        _context.CustomerTransations.RemoveRange(customerTransactions);
        _context.StockTransations.RemoveRange(stockTransactions);
    }

    public async Task<bool> DeleteInvoiceAsync(Guid id)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var invoice = await _context.Invoices
                .Include(i => i.Items)
                .FirstOrDefaultAsync(i => i.Id == id);
            
            if (invoice == null)
            {
                return false;
            }

            // Reverse transactions before deleting
            await ReverseTransactionsAsync(invoice.Id);

            // Remove all invoice items first
            if (invoice.Items != null && invoice.Items.Any())
            {
                _context.InvoiceItems.RemoveRange(invoice.Items);
            }

            _context.Invoices.Remove(invoice);
            await _context.SaveChangesAsync();
            
            await transaction.CommitAsync();
            return true;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    private static InvoiceDto MapToDto(Invoice invoice)
    {
        return new InvoiceDto
        {
            Id = invoice.Id,
            Number = invoice.Number,
            Note = invoice.Note,
            Type = invoice.Type,
            Status = invoice.Status,
            CustomerId = invoice.CustomerId,
            CreatedAt = invoice.CreatedAt,
            Customer = invoice.Customer != null ? new CustomerDto
            {
                Id = invoice.Customer.Id,
                Type = invoice.Customer.Type,
                Name = invoice.Customer.Name,
                PhoneNumber = invoice.Customer.PhoneNumber,
                Balance = invoice.Customer.Balance,
                CreatedAt = invoice.Customer.CreatedAt,
                UpdatedAt = invoice.Customer.UpdatedAt,
                CompanyId = invoice.Customer.CompanyId
            } : null,
            WarehouseId = invoice.WarehouseId,
            Warehouse = invoice.Warehouse != null ? new WarehouseDto
            {
                Id = invoice.Warehouse.Id,
                Name = invoice.Warehouse.Name
            } : null,
            Items = invoice.Items?.Select(item => new InvoiceItemDto
            {
                Id = item.Id,
                ProductId = item.ProductId,
                Price = item.Price,
                Quantity = item.Quantity,
                InvoiceId = item.InvoiceId,
                Product = new ProductDto { Id = item.ProductId, Name = item.Product.Name, Description = item.Product.Description }
            }).ToList() ?? []
        };
    }
} 