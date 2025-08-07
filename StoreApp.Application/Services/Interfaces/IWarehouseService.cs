using StoreApp.Application.DTOs;

namespace StoreApp.Application.Services.Interfaces;

public interface IWarehouseService
{
    Task<IEnumerable<WarehouseDto>> GetAllWarehousesAsync();
    Task<WarehouseDto?> GetWarehouseByIdAsync(Guid id);
    Task<WarehouseDto> CreateWarehouseAsync(CreateWarehouseDto createWarehouseDto);
    Task<WarehouseDto> UpdateWarehouseAsync(Guid id, UpdateWarehouseDto updateWarehouseDto);
    Task<bool> DeleteWarehouseAsync(Guid id);
} 