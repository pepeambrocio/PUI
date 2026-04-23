using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace PUI.Application.DTOs.Requests;

/// <summary>
/// Payload para el endpoint POST /login.
/// </summary>
public class LoginRequest
{
    [Required]
    [StringLength(50, MinimumLength = 1)]
    [JsonPropertyName("usuario")]
    public string Usuario { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 1)]
    [JsonPropertyName("clave")]
    public string Clave { get; set; } = string.Empty;
}
