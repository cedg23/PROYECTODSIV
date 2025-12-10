namespace ProyectoZOGLEY.Models.DTOS
{
    /// <summary>
    /// DTO que representa un producto en formato simple para listados,
    /// incluyendo información básica como nombre, género, categoría, precio y enlace de imagen.
    /// </summary>
    public class ProductosSimpleDTO
    {
        /// <summary>
        /// Identificador del producto.
        /// </summary>
        public int IdProducto { get; set; }

        /// <summary>
        /// Nombre del producto.
        /// </summary>
        public string NombreProducto { get; set; }

        /// <summary>
        /// Género asociado al producto (por ejemplo: masculino, femenino).
        /// </summary>
        public string Genero { get; set; }

        /// <summary>
        /// Categoría del producto (por ejemplo: camisas, pantalones).
        /// </summary>
        public string Categoria { get; set; }

        /// <summary>
        /// Precio actual del producto.
        /// </summary>
        public decimal Precio { get; set; }

        /// <summary>
        /// URL o ruta de la imagen del producto.
        /// </summary>
        public string EnlaceIMG { get; set; }
    }
}


