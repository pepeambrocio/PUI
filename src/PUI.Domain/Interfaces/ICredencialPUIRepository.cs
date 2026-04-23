using PUI.Domain.Entities;

namespace PUI.Domain.Interfaces;

public interface ICredencialPUIRepository
{
    Task<CredencialPUI?> ObtenerPorUsuarioAsync(string usuario, CancellationToken ct = default);
    Task<List<CredencialPUI>> ListarAsync(CancellationToken ct = default);
    Task AgregarAsync(CredencialPUI credencial, CancellationToken ct = default);
    Task<bool> DesactivarAsync(int id, CancellationToken ct = default);
}
