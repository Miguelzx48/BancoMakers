using BancoMakers.Aplicacion.Interfaces.Auth;
using BancoMakers.Dominio.Entidades;
using BancoMakers.Infraestructura.Interfaces.Repositorio;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace BancoMakers.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUsuarioRepositorio _usuarioRepositorio;
        private readonly IJwtTokenService _jwt;

        public AuthController(IUsuarioRepositorio usuarioRepositorio, IJwtTokenService jwt)
        {
            _usuarioRepositorio = usuarioRepositorio;
            _jwt = jwt;
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Usuario usuario)
        {
            var user = await _usuarioRepositorio.GetByEmailPassword(usuario);
            if (user == null) return Unauthorized("Credenciales no validas");

            var token = _jwt.GenerarToken(user.Id, user.Email, user.TipoUsuario);

            Response.Cookies.Append("accesss_token", token,
                new CookieOptions { HttpOnly = true, Secure = true, SameSite = SameSiteMode.Strict });

            return Ok(new { token });
        }
    }
}
