using PUI.Domain.Entities;
using PUI.Domain.Interfaces;
using PUI.Infrastructure.Persistence;

namespace PUI.Infrastructure.Repositories;

public class BitacoraRepository(PuiDbContext context) : IBitacoraRepository
{
    public async Task RegistrarAsync(BitacoraAuditoria bitacora, CancellationToken ct = default)
    {
        await context.BitacoraAuditoria.AddAsync(bitacora, ct);
        await context.SaveChangesAsync(ct);
    }
}
