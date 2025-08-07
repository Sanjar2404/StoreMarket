using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StoreApp.Application.DTOs;
using StoreApp.Application.Services.Interfaces;

namespace StoreApp.Web.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class WarehousesController : ControllerBase
{
    private readonly IWarehouseService _warehouseService;

    public WarehousesController(IWarehouseService warehouseService)
    {
        _warehouseService = warehouseService;
    }

    /// <summary>
    /// Get all warehouses
    /// </summary>
    /// <returns>List of all warehouses</returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<WarehouseDto>>> GetAll()
    {
        var warehouses = await _warehouseService.GetAllWarehousesAsync();
        return Ok(warehouses);
    }

    /// <summary>
    /// Get a warehouse by id
    /// </summary>
    /// <param name="id">Warehouse id</param>
    /// <returns>Warehouse if found, NotFound if not found</returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<WarehouseDto>> Get(Guid id)
    {
        var warehouse = await _warehouseService.GetWarehouseByIdAsync(id);
        if (warehouse == null)
        {
            return NotFound();
        }
        return Ok(warehouse);
    }

    /// <summary>
    /// Create a new warehouse
    /// </summary>
    /// <param name="createWarehouseDto">Warehouse data to create</param>
    /// <returns>Created warehouse</returns>
    [HttpPost]
    public async Task<ActionResult<WarehouseDto>> Create(CreateWarehouseDto createWarehouseDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var createdWarehouse = await _warehouseService.CreateWarehouseAsync(createWarehouseDto);
        return CreatedAtAction(nameof(GetAll), new { id = createdWarehouse.Id }, createdWarehouse);
    }

    /// <summary>
    /// Update an existing warehouse
    /// </summary>
    /// <param name="id">Warehouse id</param>
    /// <param name="updateWarehouseDto">Updated warehouse data</param>
    /// <returns>Updated warehouse</returns>
    [HttpPut("{id}")]
    public async Task<ActionResult<WarehouseDto>> Update(Guid id, UpdateWarehouseDto updateWarehouseDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var updatedWarehouse = await _warehouseService.UpdateWarehouseAsync(id, updateWarehouseDto);
            return Ok(updatedWarehouse);
        }
        catch (ArgumentException ex)
        {
            return NotFound(ex.Message);
        }
    }

    /// <summary>
    /// Delete a warehouse
    /// </summary>
    /// <param name="id">Warehouse id</param>
    /// <returns>NoContent if deleted, NotFound if not found</returns>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await _warehouseService.DeleteWarehouseAsync(id);
        if (!deleted)
        {
            return NotFound();
        }
        return NoContent();
    }
} 