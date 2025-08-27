using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BancoMakers.Aplicacion.Interfaces.Auth
{
    public interface IJwtTokenService
    {
        string GenerarToken(int idUsuario, string email, string tipoUsuario);
    }
}
