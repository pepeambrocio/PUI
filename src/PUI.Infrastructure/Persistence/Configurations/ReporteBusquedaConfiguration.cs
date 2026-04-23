using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PUI.Domain.Entities;
using PUI.Domain.Enums;

namespace PUI.Infrastructure.Persistence.Configurations;

public class ReporteBusquedaConfiguration : IEntityTypeConfiguration<ReporteBusqueda>
{
    public void Configure(EntityTypeBuilder<ReporteBusqueda> builder)
    {
        builder.ToTable("ReportesBusqueda");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.Id)
            .IsRequired()
            .HasMaxLength(75)
            .IsUnicode(false);

        builder.Property(r => r.Curp)
            .IsRequired()
            .HasMaxLength(18)
            .IsUnicode(false);

        builder.Property(r => r.Nombre)
            .HasMaxLength(50);

        builder.Property(r => r.PrimerApellido)
            .HasMaxLength(50);

        builder.Property(r => r.SegundoApellido)
            .HasMaxLength(50);

        builder.Property(r => r.FechaNacimiento)
            .HasMaxLength(10)
            .IsUnicode(false);

        builder.Property(r => r.FechaDesaparicion)
            .HasMaxLength(10)
            .IsUnicode(false);

        builder.Property(r => r.LugarNacimiento)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(r => r.SexoAsignado)
            .HasMaxLength(1)
            .IsUnicode(false);

        builder.Property(r => r.Telefono)
            .HasMaxLength(15)
            .IsUnicode(false);

        builder.Property(r => r.Correo)
            .HasMaxLength(50)
            .IsUnicode(false);

        builder.Property(r => r.Direccion)
            .HasMaxLength(500);

        builder.Property(r => r.Calle)
            .HasMaxLength(50);

        builder.Property(r => r.Numero)
            .HasMaxLength(20);

        builder.Property(r => r.Colonia)
            .HasMaxLength(50);

        builder.Property(r => r.CodigoPostal)
            .HasMaxLength(5)
            .IsUnicode(false);

        builder.Property(r => r.MunicipioOAlcaldia)
            .HasMaxLength(100);

        builder.Property(r => r.EntidadFederativa)
            .HasMaxLength(40);

        builder.Property(r => r.Estado)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(r => r.FechaRecepcion)
            .IsRequired();

        builder.Property(r => r.FechaDesactivacion);

        builder.HasIndex(r => r.Curp);
        builder.HasIndex(r => r.Estado);

        builder.HasMany(r => r.Coincidencias)
            .WithOne(c => c.ReporteBusqueda)
            .HasForeignKey(c => c.ReporteBusquedaId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(r => r.Bitacoras)
            .WithOne(b => b.ReporteBusqueda)
            .HasForeignKey(b => b.ReporteBusquedaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
