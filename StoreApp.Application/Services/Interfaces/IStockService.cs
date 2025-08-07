using StoreApp.Application.DTOs;

namespace StoreApp.Application.Services.Interfaces;

public interface IStockService
{
    Task<IEnumerable<StockDto>> GetAllStocksAsync();
    Task<StockDto?> GetStockByIdAsync(Guid id);
    Task<IEnumerable<StockTransationDto>> GetStockTransactionsAsync(Guid stockId);
    Task<StockTransationDto?> GetStockTransactionByIdAsync(Guid id);
} 