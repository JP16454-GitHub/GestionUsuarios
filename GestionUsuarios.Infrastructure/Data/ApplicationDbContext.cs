using GestionUsuarios.Domain.Entities;
using GestionUsuarios.Infrastructure.Data.Configurations;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace GestionUsuarios.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Rol> Roles { get; set; }
        public DbSet<Menu> Menus { get; set; }

        public DbSet<RolMenu> RolMenus { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuraciones
            modelBuilder.ApplyConfiguration(new UsuarioConfiguration());
            modelBuilder.ApplyConfiguration(new RolConfiguration());
            modelBuilder.ApplyConfiguration(new MenuConfiguration());
            // Aplicar todas las configuraciones
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

            // Índices únicos
            modelBuilder.Entity<Rol>()
                .HasIndex(r => r.Descripcion)
                .IsUnique();

            modelBuilder.Entity<Usuario>()
                .HasIndex(u => new { u.IdRolUsuario, u.UsuarioName, u.Nombre })
                .IsUnique();
        }
    }
}