using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PUI.Domain.Entities;

namespace PUI.Infrastructure.Persistence.Configurations;

public class BitacoraAuditoriaConfiguration : IEntityTypeConfiguration<BitacoraAuditoria>
{
    public void Configure(EntityTypeBuilder<BitacoraAuditoria> builder)
    {
        builder.ToTable("BitacoraAuditoria");

        builder.HasKey(b => b.Id);

        builder.Property(b => b.Endpoint)
            .IsRequired()
            .HasMaxLength(200)
            .IsUnicode(false);

        builder.Property(b => b.MetodoHttp)
            .IsRequired()
            .HasMaxLength(10)
            .IsUnicode(false);

        builder.Property(b => b.IpOrigen)
            .HasMaxLength(45)
            .IsUnicode(false);

        builder.Property(b => b.ReporteBusquedaId)
            .HasMaxLength(75)
            .IsUnicode(false);

        // CuerpoSolicitud puede ser JSON largo pero se omiten biométricos
        builder.Property(b => b.CuerpoSolicitud)
            .HasColumnType("nvarchar(max)");

        builder.Property(b => b.CodigoRespuesta)
            .IsRequired();

        builder.Property(b => b.Direccion)
            .IsRequired()
            .HasMaxLength(10)
            .IsUnicode(false);

        builder.Property(b => b.FechaHora)
            .IsRequired();

        builder.HasIndex(b => b.FechaHora);
        builder.HasIndex(b => b.Endpoint);
        builder.HasIndex(b => b.ReporteBusquedaId);
    }
}
