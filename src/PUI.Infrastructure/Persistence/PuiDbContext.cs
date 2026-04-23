using Microsoft.EntityFrameworkCore;
using PUI.Domain.Entities;
using PUI.Infrastructure.Persistence.Configurations;

namespace PUI.Infrastructure.Persistence;

public class PuiDbContext(DbContextOptions<PuiDbContext> options) : DbContext(options)
{
    public DbSet<CredencialPUI> CredencialesPUI => Set<CredencialPUI>();
    public DbSet<ReporteBusqueda> ReportesBusqueda => Set<ReporteBusqueda>();
    public DbSet<CoincidenciaNotificada> CoincidenciasNotificadas => Set<CoincidenciaNotificada>();
    public DbSet<BitacoraAuditoria> BitacoraAuditoria => Set<BitacoraAuditoria>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new CredencialPUIConfiguration());
        modelBuilder.ApplyConfiguration(new ReporteBusquedaConfiguration());
        modelBuilder.ApplyConfiguration(new CoincidenciaNotificadaConfiguration());
        modelBuilder.ApplyConfiguration(new BitacoraAuditoriaConfiguration());

        base.OnModelCreating(modelBuilder);
    }
}
