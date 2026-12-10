using FluentAssertions;
using Pedidos.Domain.Entities;
using Pedidos.Domain.Exceptions;
using Xunit;

namespace Pedidos.Tests
{
    public class PedidoEntityTests
    {
        [Theory]
        [InlineData(0)]
        [InlineData(-10)]
        public void Constructor_ConTotalInvalido_DebeLanzarDomainException(decimal total)
        {
            var act = () => new Pedido("PED-001", "Cliente", DateTime.UtcNow, total);
            act.Should().Throw<DomainException>().WithMessage("*mayor a 0*");
        }

        [Fact]
        public void Constructor_SinNumeroPedido_DebeLanzarDomainException()
        {
            var act = () => new Pedido("", "Cliente", DateTime.UtcNow, 100);
            act.Should().Throw<DomainException>();
        }

        [Fact]
        public void Constructor_ConDatosValidos_DebeAsignarEstadoRegistradoPorDefecto()
        {
            var pedido = new Pedido("PED-001", "Cliente", DateTime.UtcNow, 100);
            pedido.Estado.Should().Be(Pedido.ESTADO_REGISTRADO);
            pedido.Eliminado.Should().BeFalse();
        }

        [Fact]
        public void Actualizar_ConEstadoInvalido_DebeLanzarDomainException()
        {
            var pedido = new Pedido("PED-001", "Cliente", DateTime.UtcNow, 100);
            var act = () => pedido.Actualizar("Cliente", DateTime.UtcNow, 100, "EstadoInventado");
            act.Should().Throw<DomainException>().WithMessage("*inválido*");
        }

        [Fact]
        public void MarcarComoEliminado_DebeCambiarFlagEliminado()
        {
            var pedido = new Pedido("PED-001", "Cliente", DateTime.UtcNow, 100);
            pedido.MarcarComoEliminado();
            pedido.Eliminado.Should().BeTrue();
        }
    }
}
