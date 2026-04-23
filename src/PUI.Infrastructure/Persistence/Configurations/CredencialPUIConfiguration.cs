using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PUI.Domain.Entities;

namespace PUI.Infrastructure.Persistence.Configurations;

public class CredencialPUIConfiguration : IEntityTypeConfiguration<CredencialPUI>
{
    public void Configure(EntityTypeBuilder<CredencialPUI> builder)
    {
        builder.ToTable("CredencialesPUI");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Usuario)
            .IsRequired()
            .HasMaxLength(50)
            .IsUnicode(false);

        builder.HasIndex(c => c.Usuario)
            .IsUnique();

        builder.Property(c => c.ClaveHash)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(c => c.Activo)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(c => c.FechaCreacion)
            .IsRequired();

        builder.Property(c => c.FechaModificacion);
    }
}
