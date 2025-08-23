using EvaluacionGRestaurante.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EvaluacionGRestaurante.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Menu> Menus => Set<Menu>();
        public DbSet<Cliente> Clientes => Set<Cliente>();
        public DbSet<Usuario> Usuarios => Set<Usuario>();
        public DbSet<Orden> Ordenes => Set<Orden>();
        public DbSet<OrdenItem> OrdenItems => Set<OrdenItem>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var hasher = new PasswordHasher<Usuario>();
            var admin = new Usuario
            {
                UsuarioId = 1,
                Username = "admin",
                Rol = "Admin"
            };
            admin.PasswordHash = hasher.HashPassword(admin, "root");
            modelBuilder.Entity<Usuario>().HasData(admin);
        }
    }
}
