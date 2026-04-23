using PUI.Application.DTOs.Requests;

namespace PUI.Application.Interfaces;

/// <summary>
/// Cliente HTTP que llama a los endpoints expuestos por la PUI.
/// Sección 7 del manual técnico.
/// </summary>
public interface IPuiClientService
{
    /// <summary>POST /login → obtiene JWT de la PUI. Renueva si está al 80% de expiración.</summary>
    Task<string> ObtenerTokenAsync(CancellationToken ct = default);

    /// <summary>POST /notificar-coincidencia</summary>
    Task<int> NotificarCoincidenciaAsync(NotificarCoincidenciaRequest request, CancellationToken ct = default);

    /// <summary>POST /busqueda-finalizada — se llama al terminar la fase 2.</summary>
    Task<int> BusquedaFinalizadaAsync(string id, string institucionId, CancellationToken ct = default);

    /// <summary>GET /reportes — lista los reportes activos enviados a la institución.</summary>
    Task<string> ObtenerReportesAsync(CancellationToken ct = default);
}
