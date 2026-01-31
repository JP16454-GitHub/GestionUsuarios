using GestionUsuarios.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestionUsuarios.Infrastructure.Data.Configurations
{
    public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
    {
        public void Configure(EntityTypeBuilder<Usuario> builder)
        {
            builder.ToTable("Usuario");
            builder.HasKey(u => u.IdUsuario);

            builder.Property(u => u.UsuarioName)
                .IsRequired()
                .HasMaxLength(250);

            builder.Property(u => u.Password)
                .IsRequired()
                .HasMaxLength(250);

            builder.Property(u => u.Nombre)
                .IsRequired()
                .HasMaxLength(250);

            builder.Property(u => u.Estatus)
                .IsRequired()
                .HasDefaultValue(1);

            builder.HasIndex(u => new { u.IdRolUsuario, u.UsuarioName, u.Nombre })
                .IsUnique();

            builder.HasOne(u => u.RolName)
                .WithMany(r => r.Usuarios)
                .HasForeignKey(u => u.IdRolUsuario)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}