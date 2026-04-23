namespace PUI.Application.Interfaces;

/// <summary>
/// Servicio de cifrado AES-256-GCM para biométricos (fotos y huellas).
/// Sección 9 del manual técnico.
/// </summary>
public interface IBiometricoService
{
    /// <summary>Cifra bytes con AES-256-GCM y retorna base64.</summary>
    string CifrarBase64(byte[] datos);

    /// <summary>Descifra un string base64 cifrado con AES-256-GCM.</summary>
    byte[] DescifrarBase64(string datosBase64);
}
