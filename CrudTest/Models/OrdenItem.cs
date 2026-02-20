using System.ComponentModel.DataAnnotations.Schema;

namespace CrudTest.Models
{
    public class OrdenItem
    {
        //Atributos
        public int Id { get; set;  }
        //FK
        public int OrdenId {  get; set; }
        public Orden? Orden { get; set; }
        public int ProductoId { get; set; }
        public Producto? Producto { get; set; }
        public int Cantidad { get; set; }
        [Column(TypeName = "decimal(10,2)")]
        public decimal PrecioUnitario { get; set; }

        //Calculado
        [NotMapped]
        public decimal Subtotal => Cantidad * PrecioUnitario;
    }
}
