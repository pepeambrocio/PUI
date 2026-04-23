using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PUI.Domain.Entities;

namespace PUI.Infrastructure.Persistence.Configurations;

public class CoincidenciaNotificadaConfiguration : IEntityTypeConfiguration<CoincidenciaNotificada>
{
    public void Configure(EntityTypeBuilder<CoincidenciaNotificada> builder)
    {
        builder.ToTable("CoincidenciasNotificadas");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.ReporteBusquedaId)
            .IsRequired()
            .HasMaxLength(75)
            .IsUnicode(false);

        builder.Property(c => c.FaseBusqueda)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(c => c.TipoEvento)
            .HasMaxLength(500);

        builder.Property(c => c.FechaEvento)
            .HasMaxLength(10)
            .IsUnicode(false);

        builder.Property(c => c.DescripcionLugarEvento)
            .HasMaxLength(500);

        builder.Property(c => c.DireccionEvento)
            .HasMaxLength(500);

        builder.Property(c => c.CalleEvento)
            .HasMaxLength(50);

        builder.Property(c => c.NumeroEvento)
            .HasMaxLength(20);

        builder.Property(c => c.ColoniaEvento)
            .HasMaxLength(50);

        builder.Property(c => c.CodigoPostalEvento)
            .HasMaxLength(5)
            .IsUnicode(false);

        builder.Property(c => c.MunicipioOAlcaldiaEvento)
            .HasMaxLength(100);

        builder.Property(c => c.EntidadFederativaEvento)
            .HasMaxLength(40);

        builder.Property(c => c.NotificadaExitosamente)
            .IsRequired();

        builder.Property(c => c.CodigoRespuestaPUI);

        builder.Property(c => c.FechaNotificacion)
            .IsRequired();

        builder.HasIndex(c => c.ReporteBusquedaId);
        builder.HasIndex(c => c.FaseBusqueda);
    }
}
