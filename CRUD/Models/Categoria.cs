using System.ComponentModel.DataAnnotations;

namespace CRUD.Models
{
    public class Categoria
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "El nombre de la categoria es obligatorio")]
        public string NombreCategoria { get; set; }
        [Required(ErrorMessage = "El orden de la categoria es obligatorio")]
        [Range(1,int.MaxValue, ErrorMessage = "El orden debe ser mayor a 0")]
        public int Orden { get; set; }
        [Required(ErrorMessage = "La descripcion de la categoria es obligatoria")]
        public string Descripcion { get; set; }
    }
}
