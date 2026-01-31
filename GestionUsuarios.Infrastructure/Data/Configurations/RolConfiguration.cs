using GestionUsuarios.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestionUsuarios.Infrastructure.Data.Configurations
{
    public class RolConfiguration : IEntityTypeConfiguration<Rol>
    {
        public void Configure(EntityTypeBuilder<Rol> builder)
        {
            builder.ToTable("Rol");
            builder.HasKey(r => r.IdRol);

            builder.Property(r => r.Descripcion)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(r => r.Estatus)
                .IsRequired()
                .HasDefaultValue(1);

            builder.HasIndex(r => r.Descripcion)
                .IsUnique();
        }
    }
}