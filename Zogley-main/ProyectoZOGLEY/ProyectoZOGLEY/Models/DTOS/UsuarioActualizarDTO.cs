
namespace ProyectoZOGLEY.Models.DTOS
{
    /// <summary>
    /// DTO utilizado para actualizar la información de un usuario en el sistema.
    /// </summary>
    public class UsuarioActualizarDTO
    {
        /// <summary>
        /// Identificador único del usuario.
        /// </summary>
        public int IdUsuario { get; set; }

        /// <summary>
        /// Nombre y apellido del usuario (opcional).
        /// </summary>
        public string? NombreApellido { get; set; }

        /// <summary>
        /// Correo electrónico del usuario (opcional).
        /// </summary>
        public string? Email { get; set; }

        /// <summary>
        /// Contraseña del usuario (opcional).
        /// </summary>
        public string? Contrasenia { get; set; }

        /// <summary>
        /// Número de teléfono del usuario (opcional).
        /// </summary>
        public string? Telefono { get; set; }

        /// <summary>
        /// Dirección completa del usuario (opcional).
        /// </summary>
        public string? DireccionCompleta { get; set; }

        /// <summary>
        /// Provincia donde reside el usuario (opcional).
        /// </summary>
        public string? Provincia { get; set; }

        /// <summary>
        /// Distrito donde reside el usuario (opcional).
        /// </summary>
        public string? Distrito { get; set; }
    }
}

