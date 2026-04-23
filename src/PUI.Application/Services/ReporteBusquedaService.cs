using PUI.Application.DTOs;
using PUI.Application.DTOs.Requests;
using PUI.Domain.Entities;
using PUI.Domain.Enums;
using PUI.Domain.Interfaces;

namespace PUI.Application.Services;

/// <summary>
/// Orquesta la lógica de negocio para activar, desactivar reportes
/// y registrar la bitácora de auditoría.
/// </summary>
public class ReporteBusquedaService(
    IReporteBusquedaRepository reporteRepo,
    IBitacoraRepository bitacoraRepo)
{
    public async Task<ActivarResultado> ActivarAsync(ActivarReporteRequest request, string ipOrigen, CancellationToken ct = default)
    {
        // Si ya existe el id, es un registro duplicado → 409
        // ReporteBusquedaId se pasa porque el registro SÍ existe en BD (FK válida)
        if (await reporteRepo.ExisteAsync(request.Id, ct))
        {
            await RegistrarBitacoraAsync("/activar-reporte", "POST", ipOrigen,
                reporteId: request.Id, codigo: 409, direccion: "Entrante",
                cuerpoSolicitud: null, ct);
            return ActivarResultado.Duplicado;
        }

        var reporte = new ReporteBusqueda
        {
            Id = request.Id,
            Curp = request.Curp,
            Nombre = request.Nombre,
            PrimerApellido = request.PrimerApellido,
            SegundoApellido = request.SegundoApellido,
            FechaNacimiento = request.FechaNacimiento,
            FechaDesaparicion = request.FechaDesaparicion,
            LugarNacimiento = request.LugarNacimiento,
            SexoAsignado = request.SexoAsignado,
            Telefono = request.Telefono,
            Correo = request.Correo,
            Direccion = request.Direccion,
            Calle = request.Calle,
            Numero = request.Numero,
            Colonia = request.Colonia,
            CodigoPostal = request.CodigoPostal,
            MunicipioOAlcaldia = request.MunicipioOAlcaldia,
            EntidadFederativa = request.EntidadFederativa,
            Estado = EstadoReporte.Activo,
            FechaRecepcion = DateTime.UtcNow
        };

        await reporteRepo.AgregarAsync(reporte, ct);
        await RegistrarBitacoraAsync("/activar-reporte", "POST", ipOrigen,
            reporteId: request.Id, codigo: 200, direccion: "Entrante",
            cuerpoSolicitud: null, ct);
        return ActivarResultado.Creado;
    }

    public async Task<bool> DesactivarAsync(string id, string ipOrigen, CancellationToken ct = default)
    {
        var reporte = await reporteRepo.ObtenerPorIdAsync(id, ct);
        if (reporte is null)
        {
            // El id NO existe en ReportesBusqueda → ReporteBusquedaId debe ser null
            // para no violar la FK. Guardamos el id intentado en CuerpoSolicitud.
            await RegistrarBitacoraAsync("/desactivar-reporte", "POST", ipOrigen,
                reporteId: null, codigo: 404, direccion: "Entrante",
                cuerpoSolicitud: $"{{\"id_intentado\":\"{id}\"}}", ct);
            return false;
        }

        reporte.Estado = EstadoReporte.Desactivado;
        reporte.FechaDesactivacion = DateTime.UtcNow;

        await reporteRepo.ActualizarAsync(reporte, ct);
        await RegistrarBitacoraAsync("/desactivar-reporte", "POST", ipOrigen,
            reporteId: id, codigo: 200, direccion: "Entrante",
            cuerpoSolicitud: null, ct);
        return true;
    }

    private async Task RegistrarBitacoraAsync(
        string endpoint, string metodo, string? ipOrigen,
        string? reporteId, int codigo, string direccion,
        string? cuerpoSolicitud,
        CancellationToken ct)
    {
        await bitacoraRepo.RegistrarAsync(new BitacoraAuditoria
        {
            Endpoint = endpoint,
            MetodoHttp = metodo,
            IpOrigen = ipOrigen,
            ReporteBusquedaId = reporteId,   // null cuando el reporte no existe
            CuerpoSolicitud = cuerpoSolicitud, // guarda el id intentado cuando no hay FK
            CodigoRespuesta = codigo,
            Direccion = direccion,
            FechaHora = DateTime.UtcNow
        }, ct);
    }
}
