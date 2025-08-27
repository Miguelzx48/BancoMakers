using BancoMakers.Aplicacion.Interfaces.Consultas;
using BancoMakers.Dominio.Entidades;
using BancoMakers.Infraestructura.Interfaces.Repositorio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BancoMakers.Aplicacion.Consultas
{
    public class ObtenerPrestamosBancariosPorUsuario : IObtenerPrestamosBancariosPorUsuario
    {
        private readonly IPrestamoRepositorio _prestamoRepositorio;

        public ObtenerPrestamosBancariosPorUsuario(IPrestamoRepositorio prestamoRepositorio)
        {
            _prestamoRepositorio = prestamoRepositorio;
        }

        public async Task<List<Prestamo>> Ejecutar(int idUsuario)
            => await _prestamoRepositorio.GetByIdUsuarioAsync(idUsuario);
        
    }
}
