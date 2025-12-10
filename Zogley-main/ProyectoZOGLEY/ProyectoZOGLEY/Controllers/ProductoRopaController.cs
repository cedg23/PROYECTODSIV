using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ProyectoZOGLEY.Data;
using ProyectoZOGLEY.Models;


namespace ProyectoZOGLEY.Controllers

{
    [Route("api/[controller]")]
    [AllowAnonymous]
    [ApiController]

    /// <summary>
    /// Clase enfocada en los controles de la informacion de los productos.
    /// </summary>
    public class ProductoRopaController : ControllerBase
    {
            
        private readonly ApplicationDbContext _context;
        public ProductoRopaController(ApplicationDbContext context)
        {
            _context = context;
        }


        /// <summary>
        /// Procedimiento almacenado para obtener los productos por genero
        /// GET:/api/ProductoRopa/GetProductosRopaGenero
        /// </summary>
        [HttpGet("GetProductosRopaGenero")]
        public async Task<IEnumerable<ProductosRopaDTO>> ListaProductosGenero(string genero)
        {
            //Ejecucion del procedimiento con los parametros necesarios
            return await _context.Set<ProductosRopaDTO>()
                .FromSqlRaw("EXEC sp_ProductosPorGenero @Genero",
                    new SqlParameter("@Genero", genero))
                .ToListAsync();
        }

        /// <summary>
        /// Procedimiento almacenado para obtener los productos por genero y categoria
        /// GET:/api/ProductoRopa/GetProductosRopaCategoriaYgenero
        /// </summary>
        [HttpGet("GetProductosRopaCategoriaYgenero")]
        public async Task<IEnumerable<ProductosRopaDTO>> ListaProductosGeneroCategoria(string genero, string categoria)
        {
            //Ejecucion del procedimiento con los parametros necesarios
            return await _context.Set<ProductosRopaDTO>()
                .FromSqlRaw(
                    "EXEC sp_ProductosPorCategoriaYGenero @Categoria, @Genero",
                    new SqlParameter("@Categoria", categoria),
                    new SqlParameter("@Genero", genero)
               
                )
                .ToListAsync();
        }

        /// <summary>
        /// Procedimiento almacenado para obtener los productos más comprados por género
        /// GET:/api/ProductoRopa/ListaMasCompradosGenero
        /// </summary>
        [HttpGet("ListaMasCompradosGenero")]
        public async Task<IEnumerable<ProductosRopaDTO>> ListaMasCompradosGenero(string genero)
        {
            return await _context.Set<ProductosRopaDTO>()
                .FromSqlRaw(
                    "EXEC sp_ProductosMasComprados @Genero",
                    new SqlParameter("@Genero", genero)
                )
                .ToListAsync();
        }


        /// <summary>
        /// Procedimiento almacenado para obtener los productos más baratos por género
        /// GET:/api/ProductoRopa/ListaMasBaratosGenero
        /// </summary>
        [HttpGet("ListaMasBaratosGenero")]
        public async Task<IEnumerable<ProductosRopaDTO>> ListaMasBaratosGenero(string genero)
        {
            return await _context.Set<ProductosRopaDTO>()
                .FromSqlRaw(
                    "EXEC sp_ProductosMasBaratos @Genero",
                    new SqlParameter("@Genero", genero)
                )
                .ToListAsync();
        }

        /// <summary>
        /// Procedimiento almacenado para obtener los productos más nuevos por género
        /// GET:/api/ProductoRopa/ProductosNuevosPorGenero
        /// </summary>
        [HttpGet("ProductosNuevosPorGenero")]
        public async Task<IEnumerable<ProductosRopaDTO>> ProductosNuevosPorGenero(string genero)
        {
            return await _context.Set<ProductosRopaDTO>()
                .FromSqlRaw(
                    "EXEC sp_ProductosNuevosPorGenero @Genero",
                    new SqlParameter("@Genero", genero)
                )
                .ToListAsync();

        }
    }
}
