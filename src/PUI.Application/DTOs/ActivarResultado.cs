namespace PUI.Application.DTOs;

/// <summary>
/// Resultado de intentar activar un reporte de búsqueda.
/// </summary>
public enum ActivarResultado
{
    /// <summary>El reporte fue creado exitosamente.</summary>
    Creado = 1,

    /// <summary>Ya existe un reporte con el mismo id. Registro duplicado.</summary>
    Duplicado = 2
}
