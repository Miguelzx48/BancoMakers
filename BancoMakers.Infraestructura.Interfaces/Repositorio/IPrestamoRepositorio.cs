using BancoMakers.Dominio.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BancoMakers.Infraestructura.Interfaces.Repositorio
{
    public interface IPrestamoRepositorio
    {
        Task AddAsync(Prestamo prestamo);
        Task<List<Prestamo>> GetAllAsync();
        Task<List<Prestamo>> GetByIdUsuarioAsync(int idUsuario);
        Task<Prestamo> GetById(int id);
    }
}
