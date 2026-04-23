using PUI.Domain.Entities;
using PUI.Domain.Interfaces;
using PUI.Infrastructure.Persistence;

namespace PUI.Infrastructure.Repositories;

public class CoincidenciaRepository(PuiDbContext context) : ICoincidenciaRepository
{
    public async Task AgregarAsync(CoincidenciaNotificada coincidencia, CancellationToken ct = default)
    {
        await context.CoincidenciasNotificadas.AddAsync(coincidencia, ct);
        await context.SaveChangesAsync(ct);
    }
}
