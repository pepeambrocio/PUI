using Microsoft.EntityFrameworkCore;
using PUI.Domain.Entities;
using PUI.Domain.Interfaces;
using PUI.Infrastructure.Persistence;

namespace PUI.Infrastructure.Repositories;

public class CredencialPUIRepository(PuiDbContext context) : ICredencialPUIRepository
{
    public async Task<CredencialPUI?> ObtenerPorUsuarioAsync(string usuario, CancellationToken ct = default)
        => await context.CredencialesPUI
            .Where(c => c.Activo && c.Usuario == usuario)
            .FirstOrDefaultAsync(ct);

    public async Task<List<CredencialPUI>> ListarAsync(CancellationToken ct = default)
        => await context.CredencialesPUI
            .OrderBy(c => c.Usuario)
            .ToListAsync(ct);

    public async Task AgregarAsync(CredencialPUI credencial, CancellationToken ct = default)
    {
        context.CredencialesPUI.Add(credencial);
        await context.SaveChangesAsync(ct);
    }

    public async Task<bool> DesactivarAsync(int id, CancellationToken ct = default)
    {
        var credencial = await context.CredencialesPUI.FindAsync([id], ct);
        if (credencial is null) return false;

        credencial.Activo = false;
        credencial.FechaModificacion = DateTime.UtcNow;
        await context.SaveChangesAsync(ct);
        return true;
    }
}
