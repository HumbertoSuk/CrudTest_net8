using System.ComponentModel.DataAnnotations;

namespace CrudTest.Models
{
    public class Orden
    {
        //Atributos
       public int Id { get; set; }
        public DateTime FechaOrden { get; set; } = DateTime.UtcNow;
        [Required, StringLength(120)]
        public string? NombreCliente { get; set; } = string.Empty;
        public EstadoOrden Estado { get; set; } = EstadoOrden.Pendiente;

        //Navegacion 1 -> OrdenItem
        public List<OrdenItem> Items { get; set; } = new();
    }
}
