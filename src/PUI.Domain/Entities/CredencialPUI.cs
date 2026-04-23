namespace PUI.Domain.Entities;

/// <summary>
/// Almacena las credenciales de los usuarios que se autentican contra nuestra API.
/// La clave se guarda como hash bcrypt.
/// </summary>
public class CredencialPUI
{
    public int Id { get; set; }

    /// <summary>Nombre de usuario (único, máx 50 caracteres).</summary>
    public string Usuario { get; set; } = string.Empty;

    /// <summary>Hash bcrypt de la clave.</summary>
    public string ClaveHash { get; set; } = string.Empty;

    public bool Activo { get; set; } = true;

    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public DateTime? FechaModificacion { get; set; }
}
