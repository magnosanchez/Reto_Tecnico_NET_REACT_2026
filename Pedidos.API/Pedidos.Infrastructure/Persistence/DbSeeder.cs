using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Pedidos.Application.Interfaces;
using Pedidos.Domain.Entities;


namespace Pedidos.Infrastructure.Persistence
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
            var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DbSeeder");

            await context.Database.MigrateAsync();

            if (!await context.Usuarios.AnyAsync())
            {
                const string defaultPassword = "Password123!";

                context.Usuarios.AddRange(
                    new Usuario("admin@pedido.com", hasher.Hash(defaultPassword), "Administrador", Usuario.ROL_ADMIN),
                    new Usuario("user@pedido.com", hasher.Hash(defaultPassword), "Usuario Pedido", Usuario.ROL_USER)
                );

                await context.SaveChangesAsync();
                logger.LogInformation("Usuarios de prueba creados: admin@pedido.com / user@pedido.com (password: {Password})", defaultPassword);
            }

            if (!await context.Pedidos.AnyAsync())
            {
                context.Pedidos.AddRange(
                    new Pedido("PED-001", "Antonio Sanchez", DateTime.UtcNow.AddDays(-5), 250.75m, Pedido.ESTADO_COMPLETADO),
                    new Pedido("PED-002", "Jose Garcia", DateTime.UtcNow.AddDays(-2), 89.90m, Pedido.ESTADO_EN_PROCESO),
                    new Pedido("PED-003", "Carlos Ramirez", DateTime.UtcNow, 1200.00m, Pedido.ESTADO_REGISTRADO)
                );

                await context.SaveChangesAsync();
                logger.LogInformation("Pedidos de ejemplo creados.");
            }
        }
    }
}
