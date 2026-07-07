using FacturacionInventario.API.DTOs;
using FacturacionInventario.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FacturacionInventario.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProductosController : ControllerBase
{
    private readonly IProductoService _service;

    public ProductosController(IProductoService service) => _service = service;

    /// <summary>Obtener todos los productos con filtros opcionales</summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductoDto>>> GetAll(
        [FromQuery] bool? activo,
        [FromQuery] int? categoriaId,
        [FromQuery] string? busqueda)
    {
        return Ok(await _service.ObtenerTodosAsync(activo, categoriaId, busqueda));
    }

    /// <summary>Obtener productos con stock bajo</summary>
    [HttpGet("stock-bajo")]
    public async Task<ActionResult<IEnumerable<ProductoDto>>> GetStockBajo()
    {
        return Ok(await _service.ObtenerStockBajoAsync());
    }

    /// <summary>Obtener un producto por ID</summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<ProductoDto>> GetById(int id)
    {
        try { return Ok(await _service.ObtenerPorIdAsync(id)); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
    }

    /// <summary>Crear un nuevo producto</summary>
    [HttpPost]
    [Authorize(Roles = "Admin,Supervisor")]
    public async Task<ActionResult<ProductoDto>> Create([FromBody] CrearProductoDto dto)
    {
        try
        {
            var producto = await _service.CrearAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = producto.Id }, producto);
        }
        catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
    }

    /// <summary>Actualizar un producto</summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Supervisor")]
    public async Task<ActionResult<ProductoDto>> Update(int id, [FromBody] ActualizarProductoDto dto)
    {
        try { return Ok(await _service.ActualizarAsync(id, dto)); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
    }

    /// <summary>Eliminar (o desactivar) un producto</summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        try { await _service.EliminarAsync(id); return NoContent(); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
    }

    /// <summary>Ajustar stock (entrada o salida)</summary>
    [HttpPatch("{id}/stock")]
    public async Task<ActionResult<ProductoDto>> AjustarStock(int id, [FromBody] AjustarStockDto dto)
    {
        try { return Ok(await _service.AjustarStockAsync(id, dto)); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
    }
}
