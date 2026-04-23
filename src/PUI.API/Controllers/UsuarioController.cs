using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PUI.Application.DTOs.Requests;
using PUI.Domain.Entities;
using PUI.Domain.Interfaces;

namespace PUI.API.Controllers;

/// <summary>
/// Gestión de usuarios que pueden autenticarse en la API.
/// Requiere JWT Bearer.
/// </summary>
[ApiController]
[Authorize]
[Route("usuarios")]
public class UsuarioController(
    ICredencialPUIRepository credencialRepo,
    ILogger<UsuarioController> logger) : ControllerBase
{
    /// <summary>
    /// GET /usuarios
    /// Lista todos los usuarios (activos e inactivos).
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Listar(CancellationToken ct)
    {
        var usuarios = await credencialRepo.ListarAsync(ct);
        var resultado = usuarios.Select(u => new
        {
            u.Id,
            u.Usuario,
            u.Activo,
            u.FechaCreacion,
            u.FechaModificacion
        });
        return Ok(resultado);
    }

    /// <summary>
    /// POST /usuarios
    /// Crea un nuevo usuario. La clave se almacena como hash BCrypt.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] CrearUsuarioRequest request, CancellationToken ct)
    {
        var existente = await credencialRepo.ObtenerPorUsuarioAsync(request.Usuario, ct);
        if (existente is not null)
        {
            return Conflict(new { error = $"El usuario '{request.Usuario}' ya existe." });
        }

        var credencial = new CredencialPUI
        {
            Usuario = request.Usuario,
            ClaveHash = BCrypt.Net.BCrypt.HashPassword(request.Clave),
            Activo = true,
            FechaCreacion = DateTime.UtcNow
        };

        await credencialRepo.AgregarAsync(credencial, ct);
        logger.LogInformation("Usuario creado: {Usuario}", request.Usuario);

        return CreatedAtAction(nameof(Listar), new { id = credencial.Id }, new
        {
            credencial.Id,
            credencial.Usuario,
            credencial.Activo,
            credencial.FechaCreacion
        });
    }

    /// <summary>
    /// DELETE /usuarios/{id}
    /// Desactiva un usuario (soft delete).
    /// </summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Desactivar(int id, CancellationToken ct)
    {
        var resultado = await credencialRepo.DesactivarAsync(id, ct);
        if (!resultado)
            return NotFound(new { error = "Usuario no encontrado." });

        logger.LogInformation("Usuario id={Id} desactivado.", id);
        return Ok(new { message = "Usuario desactivado correctamente." });
    }
}
