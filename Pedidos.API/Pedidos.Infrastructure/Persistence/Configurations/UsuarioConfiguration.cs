using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pedidos.Domain.Entities;



namespace Pedidos.Infrastructure.Persistence.Configurations
{
    public class UsuarioConfiguration
    {
        public void Configure(EntityTypeBuilder<Usuario> builder)
        {
            builder.ToTable("Usuarios");

            builder.HasKey(u => u.Id);

            builder.Property(u => u.Email)
                .HasColumnType("varchar(200)")
                .IsRequired();

            builder.HasIndex(u => u.Email)
                .IsUnique();

            builder.Property(u => u.PasswordHash)
                .HasColumnType("varchar(500)")
                .IsRequired();

            builder.Property(u => u.Nombre)
                .HasColumnType("varchar(150)")
                .IsRequired();

            builder.Property(u => u.Rol)
                .HasColumnType("varchar(50)")
                .IsRequired();

            builder.Property(u => u.CreatedAt)
                .IsRequired();

            // Nota: el seed de usuarios de prueba NO se hace aquí con HasData porque requeriría
            // un hash BCrypt fijo embebido en la migración. En su lugar se hace en runtime
            // vía DbSeeder (Infrastructure/Persistence/DbSeeder.cs), que usa el mismo
            // IPasswordHasher que usa el login, garantizando que el hash sea siempre válido.
        }
    }
}
