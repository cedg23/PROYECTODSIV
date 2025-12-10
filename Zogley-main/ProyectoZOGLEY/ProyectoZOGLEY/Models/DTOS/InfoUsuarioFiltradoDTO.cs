
namespace ProyectoZOGLEY.Models.DTOS
{
    /// <summary>
    /// DTO que representa información filtrada de un usuario, incluyendo datos personales y ubicación.
    /// </summary>
    public class InfoUsuarioFiltradoDTO
    {
        /// <summary>
        /// Identificador único del usuario.
        /// </summary>
        public int IdUsuario { get; set; }

        /// <summary>
        /// Nombre completo del usuario.
        /// </summary>
        public string? NombreApellido { get; set; }

        /// <summary>
        /// Correo electrónico del usuario.
        /// </summary>
        public string? Email { get; set; }

        /// <summary>
        /// Contraseña del usuario.
        /// </summary>
        public string? Contrasenia { get; set; }

        /// <summary>
        /// Número de teléfono del usuario.
        /// </summary>
        public string? Telefono { get; set; }

        /// <summary>
        /// Dirección completa del usuario. Ejemplo: "La 24 de diciembre, calle Veraguas, casa 123".
        /// </summary>
        public string? DireccionCompleta { get; set; }

        /// <summary>
        /// Provincia donde reside el usuario.
        /// </summary>
        public string? Provincia { get; set; }

        /// <summary>
        /// Distrito donde reside el usuario.
        /// </summary>
        public string? Distrito { get; set; }
    }
}

