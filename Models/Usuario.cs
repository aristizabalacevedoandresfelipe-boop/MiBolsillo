using System.ComponentModel.DataAnnotations;

namespace MiBolsillo.Api.Models
{
    public class Usuario
    {
        [Key]
        public int IdUsuario { get; set; }
        public string NombreUsuario { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime FechaRegistro { get; set; }
        public string Contraseña { get; set; } = string.Empty;
    }
}