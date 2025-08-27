using BancoMakers.Aplicacion.Interfaces;
using BancoMakers.Dominio.Entidades;
using BancoMakers.Infraestructura.Interfaces.Persistencia;
using BancoMakers.Infraestructura.Interfaces.Repositorio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BancoMakers.Aplicacion.Comandos
{
    public class SolicitarPrestamoComando : ISolicitarPrestamoComando
    {
        private readonly IPrestamoRepositorio _prestamoRepositorio;
        private readonly IUnitOfWork _unitOfWork;

        public SolicitarPrestamoComando(IPrestamoRepositorio prestamoRepositorio, IUnitOfWork unitOfWork)
        {
            _prestamoRepositorio = prestamoRepositorio;
            _unitOfWork = unitOfWork;
        }

        public async Task<int> Ejecutar(Prestamo prestamo, CancellationToken cancellationToken)
        {
            if (prestamo.IdUsuarioPrestamo == 0)
                throw new ArgumentException("No existe el usuario de prestamo");

            if (prestamo.Cantidad <= 0)
                throw new ArgumentException("La cantidad del prestamo debe ser mayor a 0");

            if (prestamo.Plazo <= 0)
                throw new ArgumentException("El plazo del prestamo debe ser mayor a 0");
            
            await _unitOfWork.BeginTransactionAsync(cancellationToken);
            try
            {
                await _prestamoRepositorio.AddAsync(prestamo);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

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
