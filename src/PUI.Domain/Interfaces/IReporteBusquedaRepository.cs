using PUI.Domain.Entities;
using PUI.Domain.Enums;

namespace PUI.Domain.Interfaces;

public interface IReporteBusquedaRepository
{
    Task<ReporteBusqueda?> ObtenerPorIdAsync(string id, CancellationToken ct = default);
    Task<bool> ExisteAsync(string id, CancellationToken ct = default);
    Task AgregarAsync(ReporteBusqueda reporte, CancellationToken ct = default);
    Task ActualizarAsync(ReporteBusqueda reporte, CancellationToken ct = default);
    Task<IEnumerable<ReporteBusqueda>> ObtenerActivosAsync(CancellationToken ct = default);
}
