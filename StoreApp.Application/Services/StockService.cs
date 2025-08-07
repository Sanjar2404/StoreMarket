using Microsoft.EntityFrameworkCore;
using StoreApp.Application.Data;
using StoreApp.Application.DTOs;
using StoreApp.Application.Services.Interfaces;
using StoreApp.Entities.Models;

namespace StoreApp.Application.Services;

public class StockService : IStockService
{
    private readonly IAppDbContext _context;

    public StockService(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<StockDto>> GetAllStocksAsync()
    {
        var stocks = await _context.Stocks
            .Include(s => s.Warehouse)
            .Include(s => s.Product)
            .ToListAsync();
        return stocks.Select(MapToDto);
    }

    public async Task<StockDto?> GetStockByIdAsync(Guid id)
    {
        var stock = await _context.Stocks
            .Include(s => s.Warehouse)
            .Include(s => s.Product)
            .FirstOrDefaultAsync(s => s.Id == id);
        return stock != null ? MapToDto(stock) : null;
    }

    public async Task<IEnumerable<StockTransationDto>> GetStockTransactionsAsync(Guid stockId)
    {
        var stockTransactions = await _context.StockTransations
            .Include(st => st.Stock)
            .ThenInclude(st => st.Product)
            .Include(st => st.Stock)
            .Include(st => st.Invoice)
            .Where(st => st.StockId == stockId)
            .ToListAsync();
        return stockTransactions.Select(MapTransactionToDto);
    }

    public async Task<StockTransationDto?> GetStockTransactionByIdAsync(Guid id)
    {
        var stockTransaction = await _context.StockTransations
            .Include(st => st.Stock)
            .ThenInclude(st => st.Product)
            .Include(st => st.Stock)
            .Include(st => st.Invoice)
            .FirstOrDefaultAsync(st => st.Id == id);
        return stockTransaction != null ? MapTransactionToDto(stockTransaction) : null;
    }

    private static StockDto MapToDto(Stock stock)
    {
        return new StockDto
        {
            Id = stock.Id,
            WarehouseId = stock.WarehouseId,
            ProductId = stock.ProductId,
            CurrentQuantity = stock.CurrentQuantity,
            Warehouse = stock.Warehouse != null ? new WarehouseDto
            {
                Id = stock.Warehouse.Id,
                Name = stock.Warehouse.Name
            } : null,
            Product = stock.Product != null ? new ProductDto
            {
                Id = stock.Product.Id,
                Name = stock.Product.Name,
                Description = stock.Product.Description
            } : null
        };
    }

    private static StockTransationDto MapTransactionToDto(StockTransation stockTransaction)
    {
        return new StockTransationDto
        {
            Id = stockTransaction.Id,
            StockId = stockTransaction.StockId,
            InvoiceId = stockTransaction.InvoiceId,
            Quantity = stockTransaction.Quantity,
            Stock = stockTransaction.Stock != null ? new TransactionItemDto
            {
                Id = stockTransaction.Stock.Id,
                Name = stockTransaction.Stock.Product.Name
            } : null,
            Invoice = stockTransaction.Invoice != null ? new TransactionItemDto
            {
                Id = stockTransaction.Invoice.Id,
                Name = stockTransaction.Invoice.Number.ToString(),
            } : null
        };
    }
} 