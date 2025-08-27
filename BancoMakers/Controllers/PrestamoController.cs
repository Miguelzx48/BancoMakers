using BancoMakers.Aplicacion.Interfaces;
using BancoMakers.Aplicacion.Interfaces.Comandos;
using BancoMakers.Aplicacion.Interfaces.Consultas;
using BancoMakers.Dominio.Entidades;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace BancoMakers.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PrestamoController : ControllerBase
    {
        private readonly ISolicitarPrestamoComando _solicitarPrestamoComando;
        private readonly IObtenerPrestamosBancariosAdministrador _obtenerPrestamosBancariosAdministrador;
        private readonly IObtenerPrestamosBancariosPorUsuario _obtenerPrestamosBancariosPorUsuario;
        private readonly IActualizarEstadoPrestamoComando _actualizarEstadoPrestamoComando;

        public PrestamoController(ISolicitarPrestamoComando solicitarPrestamoComando, 
            IObtenerPrestamosBancariosAdministrador obtenerPrestamosBancariosAdministrador,
            IObtenerPrestamosBancariosPorUsuario obtenerPrestamosBancariosPorUsuario,
            IActualizarEstadoPrestamoComando actualizarEstadoPrestamoComando)
        {
            _solicitarPrestamoComando = solicitarPrestamoComando;
            _obtenerPrestamosBancariosAdministrador = obtenerPrestamosBancariosAdministrador;
            _obtenerPrestamosBancariosPorUsuario = obtenerPrestamosBancariosPorUsuario;
            _actualizarEstadoPrestamoComando = actualizarEstadoPrestamoComando;
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Post([FromBody] Prestamo prestamo, CancellationToken cancellationToken)
            => Ok(await _solicitarPrestamoComando.Ejecutar(prestamo, cancellationToken));

        [HttpGet]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Get()
            => Ok(await _obtenerPrestamosBancariosAdministrador.Ejecutar());

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> ObtenerPrestamosUsuario(int idUsuario)
            => Ok(await _obtenerPrestamosBancariosPorUsuario.Ejecutar(idUsuario));

        [HttpPut("{id}/{estado}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> ActualizarEstadoPrestamo(int idPrestamo, string estado, CancellationToken cancellationToken )
         => Ok(await _actualizarEstadoPrestamoComando.Ejecutar(idPrestamo, estado, cancellationToken));

        //// GET: api/<PrestamoController>
        //[HttpGet]
        //public IEnumerable<string> Get()
        //{
        //    return new string[] { "value1", "value2" };
        //}

        //// GET api/<PrestamoController>/5
        //[HttpGet("{id}")]
        //public string Get(int id)
        //{
        //    return "value";
        //}

        //// POST api/<PrestamoController>
        //[HttpPost]
        //public void Post([FromBody] string value)
        //{
        //}

        //// PUT api/<PrestamoController>/5
        //[HttpPut("{id}")]
        //public void Put(int id, [FromBody] string value)
        //{
        //}

        //// DELETE api/<PrestamoController>/5
        //[HttpDelete("{id}")]
        //public void Delete(int id)
        //{
        //}
    }
}
