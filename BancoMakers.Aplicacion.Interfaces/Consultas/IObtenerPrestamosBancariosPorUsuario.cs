using BancoMakers.Dominio.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BancoMakers.Aplicacion.Interfaces.Consultas
{
    public interface IObtenerPrestamosBancariosPorUsuario
    {
        Task<List<Prestamo>> Ejecutar(int idUsuario);
    }
}
