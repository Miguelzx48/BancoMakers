using BancoMakers.Dominio.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BancoMakers.Aplicacion.Interfaces.Consultas
{
    public interface IObtenerPrestamosBancariosAdministrador
    {
        Task<List<Prestamo>> Ejecutar();
    }
}
