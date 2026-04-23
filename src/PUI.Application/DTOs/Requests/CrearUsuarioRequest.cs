using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace PUI.Application.DTOs.Requests;

public class CrearUsuarioRequest
{
    [Required]
    [StringLength(50, MinimumLength = 1)]
    [JsonPropertyName("usuario")]
    public string Usuario { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 8)]
    [JsonPropertyName("clave")]
    public string Clave { get; set; } = string.Empty;
}
