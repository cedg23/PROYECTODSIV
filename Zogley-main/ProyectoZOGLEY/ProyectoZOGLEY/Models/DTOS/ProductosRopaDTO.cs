
namespace ProyectoZOGLEY.Models
{
    /// <summary>
    /// DTO sin clave primaria utilizado para recibir datos desde
    /// procedimientos almacenados relacionados con productos de ropa.
    /// </summary>
    public class ProductosRopaDTO
    {
        public int IdProducto { get; set; }

        /// <summary>
        /// Nombre del producto o prenda de ropa.
        /// </summary>
        public required string NombreProducto { get; set; }

        /// <summary>
        /// Género al que pertenece el producto (Hombre, Mujer, Unisex, etc.).
        /// </summary>
        public required string Genero { get; set; }

        /// <summary>
        /// Categoría del producto (camisetas, pantalones, calzado, etc.).
        /// </summary>
        public required string Categoria { get; set; }

        /// <summary>
        /// Precio actual del producto.
        /// </summary>
        public decimal Precio { get; set; }

        /// <summary>
        /// Enlace a imagen del producto.
        /// </summary>
        public required string EnlaceIMG { get; set; }
    }
}
