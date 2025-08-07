using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StoreApp.Application.DTOs;
using StoreApp.Application.Services.Interfaces;

namespace StoreApp.Web.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class StocksController : ControllerBase
{
    private readonly IStockService _stockService;

    public StocksController(IStockService stockService)
    {
        _stockService = stockService;
    }

    /// <summary>
    /// Get all stocks
    /// </summary>
    /// <returns>List of all stocks</returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<StockDto>>> GetAll()
    {
        var stocks = await _stockService.GetAllStocksAsync();
        return Ok(stocks);
    }

    /// <summary>
    /// Get a stock by id
    /// </summary>
    /// <param name="id">Stock id</param>
    /// <returns>Stock if found, NotFound if not found</returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<StockDto>> Get(Guid id)
    {
        var stock = await _stockService.GetStockByIdAsync(id);
        if (stock == null)
        {
            return NotFound();
        }
        return Ok(stock);
    }

    /// <summary>
    /// Get all transactions for a specific stock
    /// </summary>
    /// <param name="stockId">Stock id</param>
    /// <returns>List of stock transactions</returns>
    [HttpGet("{stockId}/transactions")]
    public async Task<ActionResult<IEnumerable<StockTransationDto>>> GetStockTransactions(Guid stockId)
    {
        var transactions = await _stockService.GetStockTransactionsAsync(stockId);
        return Ok(transactions);
    }

    /// <summary>
    /// Get a specific stock transaction by id
    /// </summary>
    /// <param name="stockId">Stock id</param>
    /// <param name="transactionId">Transaction id</param>
    /// <returns>Stock transaction if found, NotFound if not found</returns>
    [HttpGet("{stockId}/transactions/{transactionId}")]
    public async Task<ActionResult<StockTransationDto>> GetStockTransaction(Guid stockId, Guid transactionId)
    {
        var transaction = await _stockService.GetStockTransactionByIdAsync(transactionId);
        if (transaction == null || transaction.StockId != stockId)
        {
            return NotFound();
        }
        return Ok(transaction);
    }
} 