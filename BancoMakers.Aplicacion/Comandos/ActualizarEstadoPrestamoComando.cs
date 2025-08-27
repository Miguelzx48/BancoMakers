using BancoMakers.Aplicacion.Interfaces.Comandos;
using BancoMakers.Dominio.Entidades;
using BancoMakers.Dominio.Enum;
using BancoMakers.Infraestructura.Interfaces.Persistencia;
using BancoMakers.Infraestructura.Interfaces.Repositorio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace BancoMakers.Aplicacion.Comandos
{
    public class ActualizarEstadoPrestamoComando : IActualizarEstadoPrestamoComando
    {
        private readonly IPrestamoRepositorio _prestamoRepositorio;
        private readonly IUnitOfWork _unitOfWork;

        public ActualizarEstadoPrestamoComando(IPrestamoRepositorio prestamoRepositorio, IUnitOfWork unitOfWork)
        {
            _prestamoRepositorio = prestamoRepositorio;
            _unitOfWork = unitOfWork;
        }

        public async Task<int> Ejecutar(int idPrestamo, string estado, CancellationToken cancellationToken)
        {
            if (idPrestamo <= 0)
                throw new ArgumentException("El prestamo ingresado no existe");

            if (Enum.IsDefined(typeof(PrestamoEstados), estado))
                throw new ArgumentException("El estado ingresado para el prestamo no es valido");

            await _unitOfWork.BeginTransactionAsync(cancellationToken);
            try
            {
                Prestamo prestamo = await _prestamoRepositorio.GetById(idPrestamo);

                if (estado == PrestamoEstados.Aprobado.ToString())
                    prestamo.Aprobar();
                else
                    prestamo.Rechazar();

                await _unitOfWork.SaveChangesAsync();

                return prestamo.Id;
            }
            catch (Exception)
            {
                await _unitOfWork.RollbackAsync(cancellationToken);
                throw;
            }                        
        }    
    }
}
