using Microsoft.AspNetCore.Mvc;
using ProyectoZOGLEY.Models.DTOS;
using Microsoft.AspNetCore.Authorization;
using ProyectoZOGLEY.Services;

namespace ProyectoZOGLEY.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]

    /// <summary>
    /// Clase enfocada en los controles de la informacion del usuario, registrarse y logearse.
    /// </summary>
    public class UserInfoController : ControllerBase
    {
        private readonly UserInfoService _userInfoService;

        public UserInfoController(UserInfoService userInfoS)
        {
            _userInfoService = userInfoS;
        }

        /// <summary>
        /// POST: RegistrarUsuario.
        /// Con este llamamos a los procedimientos realizados en nuestro UserInfoService para registrar un nuevo usuario en la base de datos.
        /// Y lo registramos por medio de un DTO que contiene la informacion necesaria para el registro.
        /// </summary>

        [HttpPost("RegistrarUsuario")]
        public async Task<IActionResult> RegistrarUsuario([FromBody] UserInfoDTO userInfoDto)
        {
            var resultado = await _userInfoService.RegistrarUsuarioAsync(userInfoDto);

            if (!resultado.Exito)
                return BadRequest(resultado.Resultado);

            return Ok(resultado.Resultado);
        }

        /// <summary>
        ///POST: Login
        /// Verificacion del login del usuario utilizando su Email y la contraseña encriptada, utilizando el modelado creado
        /// en el DTO para el login.
        /// </summary>
        [HttpPost("Login")]

        public async Task<IActionResult> Login(LoginDTO loginDto)
        {
            var resultado = await _userInfoService.LoginUsuariosAsync(loginDto);

            if (!resultado.Exito)
                return BadRequest(resultado.Resultado);

            return Ok(resultado.Resultado);
        }


    }
}


