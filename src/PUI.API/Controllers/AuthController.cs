using Microsoft.AspNetCore.Mvc;
using PUI.Application.DTOs.Requests;
using PUI.Application.Interfaces;
using PUI.Domain.Interfaces;

namespace PUI.API.Controllers;

/// <summary>
/// Endpoint POST /login que expone nuestra institución.
/// La PUI lo consume para obtener el JWT antes de llamar a los demás endpoints.
/// Sección 8.1 del manual técnico.
/// </summary>
[ApiController]
[Route("login")]
public class AuthController(
    ICredencialPUIRepository credencialRepo,
    IJwtService jwtService,
    IBitacoraRepository bitacoraRepo,
    ILogger<AuthController> logger) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken ct)
    {
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();

        var credencial = await credencialRepo.ObtenerPorUsuarioAsync(request.Usuario, ct);
        if (credencial is null || !BCrypt.Net.BCrypt.Verify(request.Clave, credencial.ClaveHash))
        {
            logger.LogWarning("Credenciales inválidas para usuario={Usuario} desde {Ip}", request.Usuario, ip);
            await RegistrarBitacoraAsync(ip, null, 401, ct);
            return Unauthorized(new { error = "Credenciales inválidas." });
        }

        var token = jwtService.GenerarToken(request.Usuario);
        logger.LogInformation("Login exitoso para usuario={Usuario} desde {Ip}", request.Usuario, ip);
        await RegistrarBitacoraAsync(ip, null, 200, ct);

        return Ok(new { token });
    }

    private async Task RegistrarBitacoraAsync(string? ip, string? reporteId, int codigo, CancellationToken ct)
    {
        await bitacoraRepo.RegistrarAsync(new Domain.Entities.BitacoraAuditoria
        {
            Endpoint = "/login",
            MetodoHttp = "POST",
            IpOrigen = ip,
            ReporteBusquedaId = reporteId,
            CodigoRespuesta = codigo,
            Direccion = "Entrante",
            FechaHora = DateTime.UtcNow
        }, ct);
    }
}
