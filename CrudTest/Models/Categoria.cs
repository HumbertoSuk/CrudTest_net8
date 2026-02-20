using System.ComponentModel.DataAnnotations;

namespace CrudTest.Models
{
    public class Categoria
    {
        //Atributos
        public int Id { get; set; }
        [Required, StringLength(100)]
        public string Nombre { get; set; } = string.Empty;
        public bool Activa { get; set; }

        //1 -> N
        public List<Producto> Productos { get; set; } = new();
    }
}
