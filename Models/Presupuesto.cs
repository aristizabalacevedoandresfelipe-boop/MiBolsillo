using System.ComponentModel.DataAnnotations;

namespace MiBolsillo.Api.Models
{
    public class Presupuesto
    {
        [Key]
        public int IdPresupuesto { get; set; }
        public decimal MontoLimite { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }

        public int IdUsuario { get; set; }
    }
}
