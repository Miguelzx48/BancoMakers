using BancoMakers.Dominio.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BancoMakers.Infraestructura.Interfaces.Repositorio
{
    public interface IUsuarioRepositorio
    {
        Task<Usuario> GetByEmailPassword(Usuario usuario);
    }
}
