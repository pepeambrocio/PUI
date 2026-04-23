namespace PUI.Domain.Entities;

/// <summary>
/// Bitácora estructurada de todas las interacciones con la PUI
/// (requerimiento obligatorio del manual, sección Anexo 3).
/// </summary>
public class BitacoraAuditoria
{
    public long Id { get; set; }

    /// <summary>Endpoint invocado (e.g. "/activar-reporte", "/notificar-coincidencia").</summary>
    public string Endpoint { get; set; } = string.Empty;

    /// <summary>GET, POST, etc.</summary>
    public string MetodoHttp { get; set; } = string.Empty;

    /// <summary>IP de origen de la solicitud recibida o destino si es saliente.</summary>
    public string? IpOrigen { get; set; }

    public string? ReporteBusquedaId { get; set; }
    public ReporteBusqueda? ReporteBusqueda { get; set; }

    /// <summary>Cuerpo de la solicitud (sin datos biométricos ni contraseñas).</summary>
    public string? CuerpoSolicitud { get; set; }

    public int CodigoRespuesta { get; set; }

    /// <summary>Dirección: Entrante (PUI → nosotros) o Saliente (nosotros → PUI).</summary>
    public string Direccion { get; set; } = string.Empty;

    public DateTime FechaHora { get; set; } = DateTime.UtcNow;
}
