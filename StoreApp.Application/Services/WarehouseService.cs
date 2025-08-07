using Microsoft.EntityFrameworkCore;
using StoreApp.Application.Data;
using StoreApp.Application.DTOs;
using StoreApp.Application.Services.Interfaces;
using StoreApp.Entities.Models;

namespace StoreApp.Application.Services;

public class WarehouseService : IWarehouseService
{
    private readonly IAppDbContext _context;

    public WarehouseService(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<WarehouseDto>> GetAllWarehousesAsync()
    {
        var warehouses = await _context.Warehouses.ToListAsync();
        return warehouses.Select(MapToDto);
    }

    public async Task<WarehouseDto?> GetWarehouseByIdAsync(Guid id)
    {
        var warehouse = await _context.Warehouses.FindAsync(id);
        return warehouse != null ? MapToDto(warehouse) : null;
    }

    public async Task<WarehouseDto> CreateWarehouseAsync(CreateWarehouseDto createWarehouseDto)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var warehouse = new Warehouse
            {
                Id = Guid.NewGuid(),
                Name = createWarehouseDto.Name
            };

            _context.Warehouses.Add(warehouse);
            await _context.SaveChangesAsync();

            // Create stock entries for all products
            var products = await _context.Products.ToListAsync();
            var stockEntries = products.Select(product => new Stock
            {
                Id = Guid.NewGuid(),
                WarehouseId = warehouse.Id,
                ProductId = product.Id,
                CurrentQuantity = 0
            });

            _context.Stocks.AddRange(stockEntries);
            await _context.SaveChangesAsync();

            await transaction.CommitAsync();
            return MapToDto(warehouse);
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<WarehouseDto> UpdateWarehouseAsync(Guid id, UpdateWarehouseDto updateWarehouseDto)
    {
        var existingWarehouse = await _context.Warehouses.FindAsync(id);
        if (existingWarehouse == null)
        {
            throw new ArgumentException($"Warehouse with id {id} not found");
        }

        existingWarehouse.Name = updateWarehouseDto.Name;

        await _context.SaveChangesAsync();
        return MapToDto(existingWarehouse);
    }

    public async Task<bool> DeleteWarehouseAsync(Guid id)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var warehouse = await _context.Warehouses.FindAsync(id);
            if (warehouse == null)
            {
                return false;
            }

            // Delete all stock entries for this warehouse
            var stockEntries = await _context.Stocks.Where(s => s.WarehouseId == id).ToListAsync();
            _context.Stocks.RemoveRange(stockEntries);

            _context.Warehouses.Remove(warehouse);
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

    private static WarehouseDto MapToDto(Warehouse warehouse)
    {
        return new WarehouseDto
        {
            Id = warehouse.Id,
            Name = warehouse.Name
        };
    }
} 