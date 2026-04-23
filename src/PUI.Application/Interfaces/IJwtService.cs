namespace PUI.Application.Interfaces;

public interface IJwtService
{
    /// <summary>Genera un JWT firmado para la PUI (endpoint /login que nosotros exponemos).</summary>
    string GenerarToken(string usuario);

    /// <summary>Valida la firma y vigencia de un token recibido.</summary>
    bool ValidarToken(string token);
}
