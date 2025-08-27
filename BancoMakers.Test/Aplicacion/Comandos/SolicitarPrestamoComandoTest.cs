using BancoMakers.Aplicacion.Comandos;
using BancoMakers.Dominio.Entidades;
using BancoMakers.Infraestructura.Interfaces.Persistencia;
using BancoMakers.Infraestructura.Interfaces.Repositorio;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace BancoMakers.Test.Aplicacion.Comandos
{
    public class SolicitarPrestamoComandoTest
    {
        private readonly Mock<IPrestamoRepositorio> _prestamoRepositorioMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly SolicitarPrestamoComando _prestamoComando;

        public SolicitarPrestamoComandoTest()
        {
            _prestamoRepositorioMock = new Mock<IPrestamoRepositorio>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _prestamoComando = new SolicitarPrestamoComando(_prestamoRepositorioMock.Object, _unitOfWorkMock.Object);
        }

        [Fact]
        public async Task Ejecutar_ConPrestamoValido_DeberiaGuardarYRetornarId()
        {
            //arrange
            var prestamo = new Prestamo
            {
                Id = 1,
                IdUsuarioPrestamo = 10,
                Cantidad = 1000,
                Plazo = 12
            };

            var cancellationToken = new CancellationToken();

            _prestamoRepositorioMock
                .Setup(r => r.AddAsync(prestamo))
                .Returns(Task.CompletedTask);                

            _unitOfWorkMock
                .Setup(u => u.SaveChangesAsync(cancellationToken))
                .ReturnsAsync(1);

            //act
            var resultado = await _prestamoComando.Ejecutar(prestamo, cancellationToken);

            //assert
            Assert.Equal(1, resultado);
            _prestamoRepositorioMock.Verify(r => r.AddAsync(prestamo), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(cancellationToken), Times.Once);
        }
    }
}
