using System.ComponentModel.DataAnnotations;

namespace Proyecto_2_MVC.Models
{
    public class Proyecto_M
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage ="Ingrese su nombre completo")]
        [StringLength(150)]
        public string Nombre { get; set; } = string.Empty;
        [StringLength(500)]
        public string Descripcion { get; set; } = string.Empty;
        [Required(ErrorMessage = "Ingrese una fecha de inicio")]
        public DateTime FechaInicio { get; set; }
        
        public DateTime? FechaFin { get; set; }

        [Required(ErrorMessage = "Seleccione un responsable")]
        public int IdResponsable { get; set; }
        [Required(ErrorMessage = "Seleccione un estado")]
        public int IdEstado { get; set; }
        public string Creador { get; set; } = string.Empty;
        public string Responsable { get; set; } = string.Empty;
    }
}
