using BancoMakers.Dominio.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BancoMakers.Dominio.Entidades
{
    public class Prestamo
    {
        public int Id { get; set; }
        public int Cantidad { get; set; }
        public PrestamoEstados Estado { get; set; }
        public int IdUsuarioPrestamo { get; set; }
        public int Plazo { get; set; }
        public void Aprobar() => Estado = PrestamoEstados.Aprobado;

        public void Rechazar() => Estado = PrestamoEstados.Rechazado;
    }
}
