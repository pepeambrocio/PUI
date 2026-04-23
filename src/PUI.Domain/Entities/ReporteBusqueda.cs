using PUI.Domain.Enums;

namespace PUI.Domain.Entities;

/// <summary>
/// Reporte de persona desaparecida o no localizada recibido desde la PUI
/// mediante el endpoint /activar-reporte.
/// El campo Id corresponde al formato {FUB}-{UUID4}.
/// </summary>
public class ReporteBusqueda
{
    /// <summary>Identificador único: FUB-UUID4. Min:36, Max:75.</summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>CURP de 18 caracteres. ^[A-Z0-9]{18}$</summary>
    public string Curp { get; set; } = string.Empty;

    public string? Nombre { get; set; }
    public string? PrimerApellido { get; set; }
    public string? SegundoApellido { get; set; }

    /// <summary>Formato ISO 8601 YYYY-MM-DD.</summary>
    public string? FechaNacimiento { get; set; }

    /// <summary>Formato ISO 8601 YYYY-MM-DD.</summary>
    public string? FechaDesaparicion { get; set; }

    /// <summary>Valor del enum de entidad federativa o DESCONOCIDO / FORÁNEO.</summary>
    public string LugarNacimiento { get; set; } = string.Empty;

    /// <summary>H=Hombre, M=Mujer, X=Otro.</summary>
    public string? SexoAsignado { get; set; }

    public string? Telefono { get; set; }
    public string? Correo { get; set; }

    // Domicilio (plano para evitar tabla extra innecesaria en este contexto)
    public string? Direccion { get; set; }
    public string? Calle { get; set; }
    public string? Numero { get; set; }
    public string? Colonia { get; set; }
    public string? CodigoPostal { get; set; }
    public string? MunicipioOAlcaldia { get; set; }
    public string? EntidadFederativa { get; set; }

    public EstadoReporte Estado { get; set; } = EstadoReporte.Activo;

    public DateTime FechaRecepcion { get; set; } = DateTime.UtcNow;
    public DateTime? FechaDesactivacion { get; set; }

    // Navegación
    public ICollection<CoincidenciaNotificada> Coincidencias { get; set; } = [];
    public ICollection<BitacoraAuditoria> Bitacoras { get; set; } = [];
}
