using BancoMakers.Dominio.Entidades;
using BancoMakers.Infraestructura.Interfaces.Repositorio;
using BancoMakers.Infraestructura.Persistencia;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BancoMakers.Infraestructura.Repositorio
{
    public class PrestamoRepositorio : IPrestamoRepositorio
    {
        private readonly BancoDbContext _bancoDbContext;

        public PrestamoRepositorio(BancoDbContext bancoDbContext)
        {
            _bancoDbContext = bancoDbContext;
        }

        public async Task AddAsync(Prestamo prestamo) => await _bancoDbContext.Prestamos.AddAsync(prestamo);

        public async Task<List<Prestamo>> GetAllAsync() => await _bancoDbContext.Prestamos.ToListAsync();

        public async Task<List<Prestamo>> GetByIdUsuarioAsync(int idUsuario) =>
            await _bancoDbContext.Prestamos.Where(p => p.IdUsuarioPrestamo == idUsuario).ToListAsync();

        public async Task<Prestamo> GetById(int id) =>
            await _bancoDbContext.Prestamos.FirstOrDefaultAsync(p => p.Id == id);
    }
}
