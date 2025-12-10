using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoZOGLEY.Data;
using ProyectoZOGLEY.Models.DTOS;

namespace ProyectoZOGLEY.Controllers
{
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    [ApiController]

    /// <summary>
    /// Clase enfocada en los controles que puede realizar un administrador.
    /// </summary>
    public class AdministradorController : ControllerBase
    {

        private readonly ApplicationDbContext _context;

        public AdministradorController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Procedimiento almacenado para obtener las ventas del dia
        /// GET:/api/Administrador/GetVentasDelDia
        /// </summary>
        [HttpGet("GetVentasDelDia")]
        public async Task<IEnumerable<VentasDiaDTO>> ListaVentasDelDia()
        {
            //Ejecucion del procedimiento con los parametros necesarios
            return await _context.Set<VentasDiaDTO>()
                .FromSqlRaw("EXEC sp_VentasDelDia")
                .ToListAsync();
        }

        /// <summary>
        /// Procedimiento almacenado para obtener los ingresos del mes
        /// GET:/api/Administrador/GetIngresosDelMes
        /// </summary>
        [HttpGet("GetIngresosDelMes")]
        public async Task<IEnumerable<IngresosMesDTO>> ListaIngresosDelMes()
        {
            //Ejecucion del procedimiento con los parametros necesarios
            return await _context.Set<IngresosMesDTO>()
                .FromSqlRaw("EXEC sp_IngresosMesActual")
                .ToListAsync();
        }

        /// <summary>
        /// Procedimiento almacenado para obtener los registros totales de usuarios
        /// GET:/api/Administrador/GetTodosLosRegistros
        /// </summary>
        [HttpGet("GetTodosLosRegistros")]
        public async Task<IEnumerable<VentasDiaDTO>> ListaUsuariosRegistrados()
        {
            //Ejecucion del procedimiento con los parametros necesarios
            return await _context.Set<VentasDiaDTO>()
                .FromSqlRaw("EXEC sp_UsuariosRegistrados")
                .ToListAsync();
        }


        /// <summary>
        /// Obtiene todas las ventas por producto
        /// GET: /api/Administrador/VentasAgrupadasTotales
        /// </summary>
        [HttpGet("VentasAgrupadasTotales")]
        public async Task<IEnumerable<VentasAgrupadasDTO>> ListaVentasTotales()
        {
            //Ejecucion del procedimiento con los parametros necesarios
            return await _context.Set<VentasAgrupadasDTO>()
                .FromSqlRaw("EXEC sp_VentasAgrupadas")
                .ToListAsync();
        }

        /// <summary>
        /// Obtiene todas las ventas por producto
        /// GET: /api/Administrador/UsuariosTotales
        /// </summary>
        [HttpGet("UsuariosTotales")]
        public async Task<IEnumerable<UsuariosInfoCompletaDTO>> ListaUsuariosTotales()
        {
            //Ejecucion del procedimiento con los parametros necesarios
            return await _context.Set<UsuariosInfoCompletaDTO>()
                .FromSqlRaw("EXEC sp_UsuariosInfoSimple")
                .ToListAsync();
        }


        /// <summary>
        /// Obtiene todos los productos
        /// GET:/api/Administrador/ProductosTotales
        /// </summary>
        [HttpGet("ProductosTotales")]
        public async Task<IEnumerable<ProductosSimpleDTO>> ListaProductosTotales()
        {
            //Ejecucion del procedimiento con los parametros necesarios
            return await _context.Set<ProductosSimpleDTO>()
                .FromSqlRaw("EXEC sp_ProductosRopaSimple")
                .ToListAsync();
        }
    }
}
