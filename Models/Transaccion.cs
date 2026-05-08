namespace MiBolsillo.Api.Models
{
    public class Transaccion
    {
        public int IdTransaccion { get; set; }
        public int IdUsuario { get; set; }
        public int IdCategoria { get; set; }
        public decimal Monto { get; set; }
        public string Tipo { get; set; } = string.Empty; // Ingreso / Gasto
        public DateTime Fecha { get; set; }
        public string Descripcion { get; set; } = string.Empty;
    }
}