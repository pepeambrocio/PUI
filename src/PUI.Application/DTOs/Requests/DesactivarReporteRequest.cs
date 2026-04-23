using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace PUI.Application.DTOs.Requests;

/// <summary>
/// Payload recibido desde la PUI en POST /desactivar-reporte.
/// </summary>
public class DesactivarReporteRequest
{
    [Required]
    [StringLength(75, MinimumLength = 36)]
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;
}
