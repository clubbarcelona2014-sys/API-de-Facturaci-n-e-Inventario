using System.Security.Claims;
using FacturacionInventario.API.DTOs;
using FacturacionInventario.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FacturacionInventario.API.Controllers;

[ApiController]
[Route("api/[controller]")]
// [Authorize] <-- Desactivado temporalmente para pruebas en Swagger sin Token JWT
public class FacturasController : ControllerBase
{
    private readonly IFacturaService _service;

    public FacturasController(IFacturaService service) => _service = service;

    /// <summary>Obtener todas las facturas con filtros opcionales</summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<FacturaDto>>> GetAll(
        [FromQuery] DateTime? desde,
        [FromQuery] DateTime? hasta,
        [FromQuery] string? estado)
    {
        return Ok(await _service.ObtenerTodasAsync(desde, hasta, estado));
    }

    /// <summary>Obtener resumen/estadísticas de facturas</summary>
    [HttpGet("resumen")]
    public async Task<ActionResult<FacturaResumenDto>> GetResumen(
        [FromQuery] DateTime? desde,
        [FromQuery] DateTime? hasta)
    {
        return Ok(await _service.ObtenerResumenAsync(desde, hasta));
    }

    /// <summary>Obtener una factura por ID</summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<FacturaDto>> GetById(int id)
    {
        try { return Ok(await _service.ObtenerPorIdAsync(id)); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
    }

    /// <summary>Crear una nueva factura</summary>
    [HttpPost]
    public async Task<ActionResult<FacturaDto>> Create([FromBody] CrearFacturaDto dto)
    {
        // Si no hay token, asigna por defecto el ID 1 (Asegúrate de tener un usuario registrado en tu DB con ID 1)
        var claimId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var usuarioId = string.IsNullOrEmpty(claimId) ? 1 : int.Parse(claimId);

        try
        {
            var factura = await _service.CrearAsync(dto, usuarioId);
            return CreatedAtAction(nameof(GetById), new { id = factura.Id }, factura);
        }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }

    
    [HttpPatch("{id}/estado")]
    public async Task<ActionResult<FacturaDto>> CambiarEstado(int id, [FromBody] string nuevoEstado)
    {
        try { return Ok(await _service.CambiarEstadoAsync(id, nuevoEstado)); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
    }
}

