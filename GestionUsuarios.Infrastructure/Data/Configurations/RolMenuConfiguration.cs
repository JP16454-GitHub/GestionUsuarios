using GestionUsuarios.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestionUsuarios.Infrastructure.Data.Configurations
{
    public class RolMenuConfiguration : IEntityTypeConfiguration<RolMenu>
    {
        public void Configure(EntityTypeBuilder<RolMenu> builder)
        {
            builder.ToTable("RolMenu");
            builder.HasKey(rm => rm.IdRolMenu);

            builder.HasIndex(rm => new { rm.IdRol, rm.IdMenu })
                .IsUnique();

            builder.HasOne(rm => rm.Rol)
                .WithMany()
                .HasForeignKey(rm => rm.IdRol)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(rm => rm.Menu)
                .WithMany()
                .HasForeignKey(rm => rm.IdMenu)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}