using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PUI.Application.DTOs;
using PUI.Application.DTOs.Requests;
using PUI.Application.Services;
using PUI.Domain.Interfaces;

namespace PUI.API.Controllers;

/// <summary>
/// Endpoints que expone nuestra institución para que la PUI gestione reportes.
/// Todos requieren JWT Bearer (la PUI primero llama a /login).
/// Secciones 8.2, 8.3 y 8.4 del manual técnico.
/// </summary>
[ApiController]
[Authorize]
public class ReporteController(
    ReporteBusquedaService reporteService,
    IBitacoraRepository bitacoraRepo,
    ILogger<ReporteController> logger) : ControllerBase
{
    /// <summary>
    /// POST /activar-reporte
    /// La PUI nos notifica de un nuevo reporte de persona desaparecida.
    /// </summary>
    [HttpPost("activar-reporte")]
    public async Task<IActionResult> ActivarReporte([FromBody] ActivarReporteRequest request, CancellationToken ct)
    {
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
        logger.LogInformation("activar-reporte recibido para id={Id} curp={Curp} desde {Ip}", request.Id, request.Curp, ip);

        var resultado = await reporteService.ActivarAsync(request, ip ?? string.Empty, ct);

        return resultado switch
        {
            ActivarResultado.Creado => Ok(new
            {
                codigo = 200,
                message = "La solicitud de activación del reporte de búsqueda se recibió correctamente."
            }),
            ActivarResultado.Duplicado => Conflict(new
            {
                codigo = 409,
                error = "Registro duplicado.",
                detalle = $"Ya existe un reporte activo con el identificador '{request.Id}'. No se realizó ningún cambio."
            }),
            _ => StatusCode(500, new { codigo = 500, error = "Error interno al procesar la solicitud." })
        };
    }

    /// <summary>
    /// POST /activar-reporte-prueba
    /// Mismo comportamiento que /activar-reporte pero en modo de prueba.
    /// No genera búsquedas reales; solo valida conectividad y autenticación. Sección 8.3.
    /// </summary>
    [HttpPost("activar-reporte-prueba")]
    public async Task<IActionResult> ActivarReportePrueba([FromBody] ActivarReporteRequest request, CancellationToken ct)
    {
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
        logger.LogInformation("activar-reporte-prueba recibido para id={Id} desde {Ip}", request.Id, ip);

        await bitacoraRepo.RegistrarAsync(new Domain.Entities.BitacoraAuditoria
        {
            Endpoint = "/activar-reporte-prueba",
            MetodoHttp = "POST",
            IpOrigen = ip,
            ReporteBusquedaId = request.Id,
            CodigoRespuesta = 200,
            Direccion = "Entrante",
            FechaHora = DateTime.UtcNow
        }, ct);

        return Ok(new { message = "La solicitud de activación del reporte de prueba se recibió correctamente." });
    }

    /// <summary>
    /// POST /desactivar-reporte
    /// La PUI nos notifica que la persona fue localizada; debemos detener la búsqueda continua.
    /// </summary>
    [HttpPost("desactivar-reporte")]
    public async Task<IActionResult> DesactivarReporte([FromBody] DesactivarReporteRequest request, CancellationToken ct)
    {
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
        logger.LogInformation("desactivar-reporte recibido para id={Id} desde {Ip}", request.Id, ip);

        var resultado = await reporteService.DesactivarAsync(request.Id, ip ?? string.Empty, ct);

        if (!resultado)
        {
            return NotFound(new { error = "Reporte no encontrado." });
        }

        return Ok(new { message = "Reporte desactivado correctamente." });
    }
}
