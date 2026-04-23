using PUI.Domain.Entities;

namespace PUI.Domain.Interfaces;

public interface ICoincidenciaRepository
{
    Task AgregarAsync(CoincidenciaNotificada coincidencia, CancellationToken ct = default);
}
