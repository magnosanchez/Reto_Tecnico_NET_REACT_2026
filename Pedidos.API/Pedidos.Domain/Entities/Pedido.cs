using Pedidos.Domain.Exceptions;
namespace Pedidos.Domain.Entities
{
    public class Pedido
    {
        public int Id { get; private set; }
        public string NumeroPedido { get; private set; } = default!;
        public string Cliente { get; private set; } = default!;
        public DateTime Fecha { get; private set; }
        public decimal Total { get; private set; }
        public string Estado { get; private set; } = default!;
        public bool Eliminado { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? UpdatedAt { get; private set; }

        public const string ESTADO_REGISTRADO = "Registrado";
        public const string ESTADO_EN_PROCESO = "En Proceso";
        public const string ESTADO_COMPLETADO = "Completado";
        public const string ESTADO_CANCELADO = "Cancelado";

        private static readonly string[] EstadosValidos =
        {
        ESTADO_REGISTRADO, ESTADO_EN_PROCESO, ESTADO_COMPLETADO, ESTADO_CANCELADO
        };

        // Constructor privado para EF Core
        private Pedido() { }

        public Pedido(string numeroPedido, string cliente, DateTime fecha, decimal total, string? estado = null)
        {
            SetNumeroPedido(numeroPedido);
            SetCliente(cliente);
            SetFecha(fecha);
            SetTotal(total);
            Estado = string.IsNullOrWhiteSpace(estado) ? ESTADO_REGISTRADO : ValidarEstado(estado);
            Eliminado = false;
            CreatedAt = DateTime.UtcNow;
        }

        public void Actualizar(string cliente, DateTime fecha, decimal total, string estado)
        {
            SetCliente(cliente);
            SetFecha(fecha);
            SetTotal(total);
            Estado = ValidarEstado(estado);
            UpdatedAt = DateTime.UtcNow;
        }

        public void MarcarComoEliminado()
        {
            Eliminado = true;
            UpdatedAt = DateTime.UtcNow;
            Estado = "Eliminado";
        }

        private void SetNumeroPedido(string numeroPedido)
        {
            if (string.IsNullOrWhiteSpace(numeroPedido))
                throw new DomainException("El número de pedido es requerido.");
            NumeroPedido = numeroPedido.Trim();
        }

        private void SetCliente(string cliente)
        {
            if (string.IsNullOrWhiteSpace(cliente))
                throw new DomainException("El nombre del cliente es requerido.");
            Cliente = cliente.Trim();
        }

        private void SetFecha(DateTime fecha)
        {
            if (fecha == default)
                throw new DomainException("La fecha del pedido es requerida.");
            Fecha = fecha;
        }

        private void SetTotal(decimal total)
        {
            if (total <= 0)
                throw new DomainException("El total del pedido debe ser mayor a 0.");
            Total = total;
        }

        private static string ValidarEstado(string estado)
        {
            if (!EstadosValidos.Contains(estado, StringComparer.OrdinalIgnoreCase))
                throw new DomainException($"Estado '{estado}' inválido. Valores permitidos: {string.Join(", ", EstadosValidos)}");
            return estado;
        }
    }
}
