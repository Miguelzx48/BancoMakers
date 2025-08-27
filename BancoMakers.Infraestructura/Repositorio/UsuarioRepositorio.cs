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
    public class UsuarioRepositorio : IUsuarioRepositorio
    {
        private readonly BancoDbContext _bancoDbContext;

        public UsuarioRepositorio(BancoDbContext bancoDbContext) => _bancoDbContext = bancoDbContext;

        public async Task<Usuario> GetByEmailPassword(Usuario usuario) =>
            await _bancoDbContext.Usuarios.FirstOrDefaultAsync(u => u.Email == usuario.Email && u.Password == usuario.Password);
    }
}
