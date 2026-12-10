using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pedidos.Domain.Entities;

namespace Pedidos.Infrastructure.Persistence.Configurations
{
    public class PedidoConfiguration
    {
        public void Configure(EntityTypeBuilder<Pedido> builder)
        {
            builder.ToTable("Pedidos");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.NumeroPedido)
                .HasColumnType("varchar(50)")
                .IsRequired();

            builder.HasIndex(p => p.NumeroPedido)
                .IsUnique();

            builder.Property(p => p.Cliente)
                .HasColumnType("varchar(150)")
                .IsRequired();

            builder.Property(p => p.Fecha)
                .HasColumnType("datetime")
                .IsRequired();

            builder.Property(p => p.Total)
                .HasColumnType("decimal(10,2)")
                .IsRequired();

            builder.Property(p => p.Estado)
                .HasColumnType("varchar(50)")
                .IsRequired();

            builder.Property(p => p.Eliminado)
                .HasDefaultValue(false)
                .IsRequired();

            builder.Property(p => p.CreatedAt)
                .IsRequired();

            // Filtro global: los pedidos eliminados lógicamente no aparecen en consultas por defecto
            builder.HasQueryFilter(p => !p.Eliminado);
        }
    }
}
