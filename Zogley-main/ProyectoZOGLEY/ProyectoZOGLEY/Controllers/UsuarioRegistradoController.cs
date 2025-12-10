using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProyectoZOGLEY.Data;
using ProyectoZOGLEY.Models.DTOS;
using ProyectoZOGLEY.Services;

namespace ProyectoZOGLEY.Controllers
{
    [Route("api/[controller]")]
    [Authorize(Roles = "Cliente")]
    [ApiController]

    /// <summary>
    /// Clase enfocada en todos los procesos que puede realizar un cliente con una sesion iniciada.
    /// </summary>
    public class UsuarioRegistradoController : Controller
    {
        private readonly UsuarioRegistradoService _usuarioRegistradoService;
        private readonly ApplicationDbContext _context;

        public UsuarioRegistradoController(UsuarioRegistradoService usuarioRegistradoService, ApplicationDbContext context)
        {
            _usuarioRegistradoService = usuarioRegistradoService;
            _context = context;
        }

        /// <summary>
        /// Registro de cada compra realizada por el usuario 
        /// POST: /api/UsuarioRegistrado/RegistrarCompra
        /// </summary>
        [HttpPost("RegistrarCompra")]
        public async Task<IActionResult> RegistrarCompra([FromBody] RegistrarPedidoDTO dto)
        {
            try
            {
                if (dto == null || dto.Productos == null || dto.Productos.Count == 0)
                    return BadRequest("El pedido no contiene productos.");

                var idPedido = await _usuarioRegistradoService.RegistrarPedidoAsync(dto);

                var respuesta = new PedidoRespuestaDTO
                {
                    IdPedido = idPedido,
                    Mensaje = "Pedido registrado correctamente"
                };

                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error interno del servidor",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// Obtiene la informacion de un usuario por su ID
        /// GET: /api/UsuarioRegistrado/InformacionUsuario
        /// </summary>
        [HttpGet("InformacionUsuario")]
        public async Task<IActionResult> InformacionUsuario(int id)
        {
            try
            {
                var usuario = await _usuarioRegistradoService.ObtenerPorIdUsuario(id);
                if (usuario == null)
                {
                    return NotFound(new
                    {
                        mensaje = $"No se encontro un usuario con este id {id}"
                    });
                }
                return Ok(usuario);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    mensaje = "Error al obtener la informacion de usuario",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// Actualiza la informacion de un usuario existente
        /// PUT: /api/UsuarioRegistrado/ActualizarInformacionUsuario
        /// </summary>
        [HttpPut("ActualizarInformacionUsuario")]
        public async Task<IActionResult> ActualizarUsuario([FromBody] UsuarioActualizarDTO model)
        {
            try
            {
                await _usuarioRegistradoService.ActualizarUsuarioAsync(model);
                return Ok(new { exito = true, mensaje = "Usuario actualizado correctamente" });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { exito = false, mensaje = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { exito = false, mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { exito = false, mensaje = "Error en el servidor", detalle = ex.Message });
            }
        }

    }
}