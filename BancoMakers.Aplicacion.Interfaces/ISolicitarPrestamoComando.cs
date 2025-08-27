using BancoMakers.Dominio.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BancoMakers.Aplicacion.Interfaces
{
    public interface ISolicitarPrestamoComando
    {
        Task<int> Ejecutar(Prestamo prestamo, CancellationToken cancellationToken);
    }
}
