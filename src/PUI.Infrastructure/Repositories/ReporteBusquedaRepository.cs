using Microsoft.EntityFrameworkCore;
using PUI.Domain.Entities;
using PUI.Domain.Enums;
using PUI.Domain.Interfaces;
using PUI.Infrastructure.Persistence;

namespace PUI.Infrastructure.Repositories;

public class ReporteBusquedaRepository(PuiDbContext context) : IReporteBusquedaRepository
{
    public async Task<ReporteBusqueda?> ObtenerPorIdAsync(string id, CancellationToken ct = default)
        => await context.ReportesBusqueda.FirstOrDefaultAsync(r => r.Id == id, ct);

    public async Task<bool> ExisteAsync(string id, CancellationToken ct = default)
        => await context.ReportesBusqueda.AnyAsync(r => r.Id == id, ct);

    public async Task AgregarAsync(ReporteBusqueda reporte, CancellationToken ct = default)
    {
        await context.ReportesBusqueda.AddAsync(reporte, ct);
        await context.SaveChangesAsync(ct);
    }

    public async Task ActualizarAsync(ReporteBusqueda reporte, CancellationToken ct = default)
    {
        context.ReportesBusqueda.Update(reporte);
        await context.SaveChangesAsync(ct);
    }

    public async Task<IEnumerable<ReporteBusqueda>> ObtenerActivosAsync(CancellationToken ct = default)
        => await context.ReportesBusqueda
            .Where(r => r.Estado == EstadoReporte.Activo)
            .ToListAsync(ct);
}
