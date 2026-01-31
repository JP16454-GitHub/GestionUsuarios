using GestionUsuarios.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestionUsuarios.Infrastructure.Data.Configurations
{
    public class MenuConfiguration : IEntityTypeConfiguration<Menu>
    {
        public void Configure(EntityTypeBuilder<Menu> builder)
        {
            builder.ToTable("Menu");
            builder.HasKey(m => m.IdMenu);

            builder.Property(m => m.Descripcion)
                .HasMaxLength(50);

            builder.Property(m => m.Url)
                .HasMaxLength(50);

            builder.Property(m => m.Estatus)
                .HasDefaultValue(1);

            builder.HasOne(m => m.MenuPadre)
                .WithMany(m => m.SubMenus)
                .HasForeignKey(m => m.IdMenuPadre)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}