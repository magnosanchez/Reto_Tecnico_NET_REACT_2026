using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Pedidos.Application.DTOs;
using Pedidos.Application.Services;
using Pedidos.Domain.Entities;
using Pedidos.Domain.Exceptions;
using Pedidos.Domain.Interfaces;
using Xunit;

namespace Pedidos.Tests
{
    public class PedidoServiceTests
    {
        private readonly Mock<IPedidoRepository> _repositoryMock = new();
        private readonly PedidoService _sut;

        public PedidoServiceTests()
        {
            _sut = new PedidoService(_repositoryMock.Object, NullLogger<PedidoService>.Instance);
        }

        [Fact]
        public async Task CreateAsync_ConTotalMenorOIgualACero_DebeLanzarDomainException()
        {
            // Arrange
            var request = new CreatePedidoRequest { NumeroPedido = "PED-005", Cliente = "Cliente X", Fecha = DateTime.UtcNow, Total = 0 };
            _repositoryMock.Setup(r => r.ExistsByNumeroPedidoAsync(request.NumeroPedido, null, default)).ReturnsAsync(false);

            // Act
            var act = async () => await _sut.CreateAsync(request);

            // Assert
            await act.Should().ThrowAsync<DomainException>()
                .WithMessage("*mayor a 0*");
        }

        [Fact]
        public async Task CreateAsync_ConNumeroPedidoDuplicado_DebeLanzarConflictException()
        {
            // Arrange
            var request = new CreatePedidoRequest { NumeroPedido = "PED-005", Cliente = "Cliente X", Fecha = DateTime.UtcNow, Total = 100 };
            _repositoryMock.Setup(r => r.ExistsByNumeroPedidoAsync(request.NumeroPedido, null, default)).ReturnsAsync(true);

            // Act
            var act = async () => await _sut.CreateAsync(request);

            // Assert
            await act.Should().ThrowAsync<ConflictException>();
            _repositoryMock.Verify(r => r.AddAsync(It.IsAny<Pedido>(), default), Times.Never);
        }

        [Fact]
        public async Task CreateAsync_ConDatosValidos_DebeCrearYPersistirElPedido()
        {
            // Arrange
            var request = new CreatePedidoRequest { NumeroPedido = "PED-005", Cliente = "Cliente X", Fecha = DateTime.UtcNow, Total = 100.50m };
            _repositoryMock.Setup(r => r.ExistsByNumeroPedidoAsync(request.NumeroPedido, null, default)).ReturnsAsync(false);

            // Act
            var result = await _sut.CreateAsync(request);

            // Assert
            result.NumeroPedido.Should().Be("PED-005");
            result.Total.Should().Be(100.50m);
            _repositoryMock.Verify(r => r.AddAsync(It.IsAny<Pedido>(), default), Times.Once);
            _repositoryMock.Verify(r => r.SaveChangesAsync(default), Times.Once);
        }

        [Fact]
        public async Task GetByIdAsync_ConIdInexistente_DebeLanzarNotFoundException()
        {
            // Arrange
            _repositoryMock.Setup(r => r.GetByIdAsync(999, default)).ReturnsAsync((Pedido?)null);

            // Act
            var act = async () => await _sut.GetByIdAsync(999);

            // Assert
            await act.Should().ThrowAsync<NotFoundException>();
        }

        [Fact]
        public async Task DeleteAsync_DebeHacerEliminacionLogica()
        {
            // Arrange
            var pedido = new Pedido("PED-005", "Cliente Y", DateTime.UtcNow, 50m);
            _repositoryMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(pedido);

            // Act
            await _sut.DeleteAsync(1);

            // Assert
            pedido.Eliminado.Should().BeTrue();
            _repositoryMock.Verify(r => r.Update(pedido), Times.Once);
            _repositoryMock.Verify(r => r.SaveChangesAsync(default), Times.Once);
        }
    }
}
