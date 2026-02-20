using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CrudTest.Models
{
    public class Producto
    {
        //Atributos
        public int Id { get; set; }
        [Required]
        public int CategoriaId { get; set; }
        //Navegacion
        public Categoria? Categoria { get; set; }
        [Required, StringLength(100)]
        public string Nombre { get; set; }
        [Column(TypeName ="decimal(10,2)")]
        public decimal Precio { get; set; }
        public int Stock {  get; set; } = 0;
        public bool? Activo { get; set; } = true;

        public List<OrdenItem> OrdenItems { get; set; } = new();


    }
}
