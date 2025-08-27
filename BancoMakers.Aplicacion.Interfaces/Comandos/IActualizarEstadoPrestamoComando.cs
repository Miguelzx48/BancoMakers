using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BancoMakers.Aplicacion.Interfaces.Comandos
{
    public interface IActualizarEstadoPrestamoComando
    {
        Task<int> Ejecutar(int idPrestamo, string estado, CancellationToken cancellationToken);
    }
}
