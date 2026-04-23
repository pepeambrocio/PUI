using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace PUI.Application.DTOs.Requests;

/// <summary>
/// Payload enviado a la PUI en POST /notificar-coincidencia.
/// Los campos tipo_evento, fecha_evento, descripcion_lugar_evento y direccion_evento
/// solo se incluyen en fase 2 y 3.
/// </summary>
public class NotificarCoincidenciaRequest
{
    [Required]
    [StringLength(18, MinimumLength = 18)]
    [RegularExpression(@"^[A-Z0-9]{18}$")]
    [JsonPropertyName("curp")]
    public string Curp { get; set; } = string.Empty;

    [JsonPropertyName("nombre_completo")]
    public NombreCompletoDto? NombreCompleto { get; set; }

    [StringLength(10, MinimumLength = 10)]
    [RegularExpression(@"^\d{4}-\d{2}-\d{2}$", ErrorMessage = "Formato de fecha inválido. Use YYYY-MM-DD.")]
    [JsonPropertyName("fecha_nacimiento")]
    public string? FechaNacimiento { get; set; }

    [Required]
    [StringLength(20)]
    [JsonPropertyName("lugar_nacimiento")]
    public string LugarNacimiento { get; set; } = string.Empty;

    [RegularExpression(@"^[MHX]{1}$")]
    [JsonPropertyName("sexo_asignado")]
    public string? SexoAsignado { get; set; }

    [StringLength(15)]
    [RegularExpression(@"^\+?\d{0,15}$", ErrorMessage = "Formato de teléfono inválido. Use solo dígitos, opcionalmente con '+' al inicio.")]
    [JsonPropertyName("telefono")]
    public string? Telefono { get; set; }

    [StringLength(50)]
    [RegularExpression(@"^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,50}$", ErrorMessage = "Formato de correo electrónico inválido.")]
    [JsonPropertyName("correo")]
    public string? Correo { get; set; }

    [JsonPropertyName("domicilio")]
    public DomicilioDto? Domicilio { get; set; }

    /// <summary>
    /// Fotos cifradas con AES-256-GCM y codificadas en base64.
    /// Resolución mínima 300 ppi, máx 240KB por foto.
    /// </summary>
    [JsonPropertyName("fotos")]
    public List<string>? Fotos { get; set; }

    [StringLength(20)]
    [JsonPropertyName("formato_fotos")]
    public string? FormatoFotos { get; set; }

    /// <summary>
    /// Huellas con etiquetas del Anexo 4 (rone, rtwo, ... lpalm).
    /// Cada huella cifrada con AES-256-GCM y codificada en base64.
    /// Resolución mínima 500 ppi, escala de grises 8 bits.
    /// </summary>
    [JsonPropertyName("huellas")]
    public HuellasDto? Huellas { get; set; }

    [StringLength(50)]
    [JsonPropertyName("formato_huellas")]
    public string? FormatoHuellas { get; set; }

    [Required]
    [StringLength(75, MinimumLength = 36)]
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [Required]
    [StringLength(13, MinimumLength = 4)]
    [RegularExpression(@"^[A-Z0-9]{4,13}$")]
    [JsonPropertyName("institucion_id")]
    public string InstitucionId { get; set; } = string.Empty;

    // Solo fase 2 y 3
    [StringLength(500)]
    [JsonPropertyName("tipo_evento")]
    public string? TipoEvento { get; set; }

    [StringLength(10, MinimumLength = 10)]
    [RegularExpression(@"^\d{4}-\d{2}-\d{2}$", ErrorMessage = "Formato de fecha_evento inválido. Use YYYY-MM-DD.")]
    [JsonPropertyName("fecha_evento")]
    public string? FechaEvento { get; set; }

    [StringLength(500)]
    [JsonPropertyName("descripcion_lugar_evento")]
    public string? DescripcionLugarEvento { get; set; }

    [JsonPropertyName("direccion_evento")]
    public DomicilioDto? DireccionEvento { get; set; }

    [Required]
    [RegularExpression(@"^[1-3]$")]
    [JsonPropertyName("fase_busqueda")]
    public string FaseBusqueda { get; set; } = string.Empty;
}

public class NombreCompletoDto
{
    [StringLength(50, MinimumLength = 1)]
    [RegularExpression(@"^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ '\-]{1,50}$", ErrorMessage = "El nombre solo puede contener letras, espacios, apóstrofes y guiones.")]
    [JsonPropertyName("nombre")]
    public string? Nombre { get; set; }

    [StringLength(50, MinimumLength = 1)]
    [RegularExpression(@"^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ '\-]{1,50}$", ErrorMessage = "El primer apellido solo puede contener letras, espacios, apóstrofes y guiones.")]
    [JsonPropertyName("primer_apellido")]
    public string? PrimerApellido { get; set; }

    [StringLength(50, MinimumLength = 1)]
    [RegularExpression(@"^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ '\-]{1,50}$", ErrorMessage = "El segundo apellido solo puede contener letras, espacios, apóstrofes y guiones.")]
    [JsonPropertyName("segundo_apellido")]
    public string? SegundoApellido { get; set; }
}

public class DomicilioDto
{
    [StringLength(500)]
    [RegularExpression(@"^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ0-9 .,#'/:()\\-]{0,500}$", ErrorMessage = "La dirección contiene caracteres no permitidos.")]
    [JsonPropertyName("direccion")]
    public string? Direccion { get; set; }

    [StringLength(50)]
    [RegularExpression(@"^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ0-9 .,#'/:()\\-]{0,50}$", ErrorMessage = "La calle contiene caracteres no permitidos.")]
    [JsonPropertyName("calle")]
    public string? Calle { get; set; }

    [StringLength(20)]
    [RegularExpression(@"^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ0-9 .,#'/:()\\-]{0,20}$", ErrorMessage = "El número contiene caracteres no permitidos.")]
    [JsonPropertyName("numero")]
    public string? Numero { get; set; }

    [StringLength(50)]
    [RegularExpression(@"^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ0-9 .,#'/:()\\-]{0,50}$", ErrorMessage = "La colonia contiene caracteres no permitidos.")]
    [JsonPropertyName("colonia")]
    public string? Colonia { get; set; }

    [StringLength(5)]
    [RegularExpression(@"^\d{0,5}$", ErrorMessage = "El código postal debe contener solo dígitos (máx 5).")]
    [JsonPropertyName("codigo_postal")]
    public string? CodigoPostal { get; set; }

    [StringLength(100)]
    [RegularExpression(@"^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ0-9 .,#'/:()\\-]{0,100}$", ErrorMessage = "El municipio o alcaldía contiene caracteres no permitidos.")]
    [JsonPropertyName("municipio_o_alcaldia")]
    public string? MunicipioOAlcaldia { get; set; }

    [StringLength(40)]
    [RegularExpression(@"^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ0-9 .,#'/:()\\-]{0,40}$", ErrorMessage = "La entidad federativa contiene caracteres no permitidos.")]
    [JsonPropertyName("entidad_federativa")]
    public string? EntidadFederativa { get; set; }
}

/// <summary>Etiquetas definidas en el Anexo 4 del manual.</summary>
public class HuellasDto
{
    [JsonPropertyName("rone")] public string? Rone { get; set; }
    [JsonPropertyName("rtwo")] public string? Rtwo { get; set; }
    [JsonPropertyName("rthree")] public string? Rthree { get; set; }
    [JsonPropertyName("rfour")] public string? Rfour { get; set; }
    [JsonPropertyName("rfive")] public string? Rfive { get; set; }
    [JsonPropertyName("lone")] public string? Lone { get; set; }
    [JsonPropertyName("ltwo")] public string? Ltwo { get; set; }
    [JsonPropertyName("lthree")] public string? Lthree { get; set; }
    [JsonPropertyName("lfour")] public string? Lfour { get; set; }
    [JsonPropertyName("lfive")] public string? Lfive { get; set; }
    [JsonPropertyName("rpalm")] public string? Rpalm { get; set; }
    [JsonPropertyName("lpalm")] public string? Lpalm { get; set; }
}
