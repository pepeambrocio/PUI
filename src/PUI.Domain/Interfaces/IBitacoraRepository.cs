using PUI.Domain.Entities;

namespace PUI.Domain.Interfaces;

public interface IBitacoraRepository
{
    Task RegistrarAsync(BitacoraAuditoria bitacora, CancellationToken ct = default);
}
