using PUI.Domain.Enums;

namespace PUI.Domain.Entities;

/// <summary>
/// Registro de cada coincidencia enviada a la PUI mediante /notificar-coincidencia.
/// </summary>
public class CoincidenciaNotificada
{
    public int Id { get; set; }

    public string ReporteBusquedaId { get; set; } = string.Empty;
    public ReporteBusqueda ReporteBusqueda { get; set; } = null!;

    public FaseBusqueda FaseBusqueda { get; set; }

    // Datos de evento (solo fase 2 y 3)
    public string? TipoEvento { get; set; }
    public string? FechaEvento { get; set; }
    public string? DescripcionLugarEvento { get; set; }

    // Dirección del evento
    public string? DireccionEvento { get; set; }
    public string? CalleEvento { get; set; }
    public string? NumeroEvento { get; set; }
    public string? ColoniaEvento { get; set; }
    public string? CodigoPostalEvento { get; set; }
    public string? MunicipioOAlcaldiaEvento { get; set; }
    public string? EntidadFederativaEvento { get; set; }

    /// <summary>Indica si la PUI respondió 200 OK.</summary>
    public bool NotificadaExitosamente { get; set; }
    public int? CodigoRespuestaPUI { get; set; }

    public DateTime FechaNotificacion { get; set; } = DateTime.UtcNow;
}
