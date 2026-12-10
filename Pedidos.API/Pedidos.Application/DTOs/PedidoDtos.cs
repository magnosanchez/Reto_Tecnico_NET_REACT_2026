using System.ComponentModel.DataAnnotations;

namespace Pedidos.Application.DTOs
{
    public record PedidoResponse(
    int Id,
    string NumeroPedido,
    string Cliente,
    DateTime Fecha,
    decimal Total,
    string Estado
    );
    public class CreatePedidoRequest
    {
        [Required(ErrorMessage = "El número de pedido es requerido.")]
        [StringLength(50)]
        public string NumeroPedido { get; set; } = default!;

        [Required(ErrorMessage = "El cliente es requerido.")]
        [StringLength(150)]
        public string Cliente { get; set; } = default!;

        [Required(ErrorMessage = "La fecha es requerida.")]
        public DateTime Fecha { get; set; }

        [Required(ErrorMessage = "El total es requerido.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El total debe ser mayor a 0.")]
        public decimal Total { get; set; }

        [StringLength(50)]
        public string? Estado { get; set; }
    }

    public class UpdatePedidoRequest
    {
        [Required(ErrorMessage = "El cliente es requerido.")]
        [StringLength(150)]
        public string Cliente { get; set; } = default!;

        [Required(ErrorMessage = "La fecha es requerida.")]
        public DateTime Fecha { get; set; }

        [Required(ErrorMessage = "El total es requerido.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El total debe ser mayor a 0.")]
        public decimal Total { get; set; }

        [Required(ErrorMessage = "El estado es requerido.")]
        [StringLength(50)]
        public string Estado { get; set; } = default!;
    }
}
