
namespace ProyectoZOGLEY.Models.DTOS
{
    /// <summary>
    /// DTO que representa la información completa de un usuario, utilizada en los 
    /// procedimientos relacionados con el administrador
    /// </summary>
    public class UsuariosInfoCompletaDTO
    {
        /// <summary>
        /// Nombre y apellido del usuario.
        /// </summary>
        public string? NombreApellido { get; set; }

        /// <summary>
        /// Correo electrónico del usuario.
        /// </summary>
        public string? Email { get; set; }

        /// <summary>
        /// Número telefónico del usuario.
        /// </summary>
        public string? Telefono { get; set; }

        /// <summary>
        /// Rol asignado al usuario dentro del sistema (por ejemplo: Administrador, Cliente).
        /// </summary>
        public string? Rol { get; set; }
    }
}
