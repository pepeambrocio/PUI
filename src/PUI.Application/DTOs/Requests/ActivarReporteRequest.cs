using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace PUI.Application.DTOs.Requests;

/// <summary>
/// Payload recibido desde la PUI en POST /activar-reporte y POST /activar-reporte-prueba.
/// </summary>
public class ActivarReporteRequest
{
    [Required]
    [StringLength(75, MinimumLength = 36)]
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [Required]
    [StringLength(18, MinimumLength = 18)]
    [RegularExpression(@"^[A-Z0-9]{18}$", ErrorMessage = "La CURP debe tener exactamente 18 caracteres alfanuméricos en mayúsculas.")]
    [JsonPropertyName("curp")]
    public string Curp { get; set; } = string.Empty;

    [StringLength(50)]
    [JsonPropertyName("nombre")]
    public string? Nombre { get; set; }

    [StringLength(50)]
    [JsonPropertyName("primer_apellido")]
    public string? PrimerApellido { get; set; }

    [StringLength(50)]
    [JsonPropertyName("segundo_apellido")]
    public string? SegundoApellido { get; set; }

    [StringLength(10, MinimumLength = 10)]
    [RegularExpression(@"^\d{4}-\d{2}-\d{2}$", ErrorMessage = "Formato de fecha inválido. Use YYYY-MM-DD.")]
    [JsonPropertyName("fecha_nacimiento")]
    public string? FechaNacimiento { get; set; }

    [StringLength(10, MinimumLength = 10)]
    [RegularExpression(@"^\d{4}-\d{2}-\d{2}$", ErrorMessage = "Formato de fecha inválido. Use YYYY-MM-DD.")]
    [JsonPropertyName("fecha_desaparicion")]
    public string? FechaDesaparicion { get; set; }

    [Required]
    [StringLength(20)]
    [JsonPropertyName("lugar_nacimiento")]
    public string LugarNacimiento { get; set; } = string.Empty;

    [StringLength(1, MinimumLength = 1)]
    [RegularExpression(@"^[MHX]{1}$", ErrorMessage = "Sexo asignado inválido. Use H, M o X.")]
    [JsonPropertyName("sexo_asignado")]
    public string? SexoAsignado { get; set; }

    [StringLength(15)]
    [RegularExpression(@"^\+?\d{0,15}$", ErrorMessage = "Formato de teléfono inválido.")]
    [JsonPropertyName("telefono")]
    public string? Telefono { get; set; }

    [StringLength(50)]
    [JsonPropertyName("correo")]
    public string? Correo { get; set; }

    [StringLength(500)]
    [JsonPropertyName("direccion")]
    public string? Direccion { get; set; }

    [StringLength(50)]
    [JsonPropertyName("calle")]
    public string? Calle { get; set; }

    [StringLength(20)]
    [JsonPropertyName("numero")]
    public string? Numero { get; set; }

    [StringLength(50)]
    [JsonPropertyName("colonia")]
    public string? Colonia { get; set; }

    [StringLength(5)]
    [RegularExpression(@"^\d{0,5}$", ErrorMessage = "Código postal inválido.")]
    [JsonPropertyName("codigo_postal")]
    public string? CodigoPostal { get; set; }

    [StringLength(100)]
    [JsonPropertyName("municipio_o_alcaldia")]
    public string? MunicipioOAlcaldia { get; set; }

    [StringLength(40)]
    [JsonPropertyName("entidad_federativa")]
    public string? EntidadFederativa { get; set; }
}
