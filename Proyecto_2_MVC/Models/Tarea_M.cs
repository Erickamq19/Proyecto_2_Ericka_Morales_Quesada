using System.ComponentModel.DataAnnotations;

namespace Proyecto_2_MVC.Models
{
    public class Tarea_M
    {

       
        public int Id { get; set; }
        [Required(ErrorMessage = "Ingrese un título")]
        [StringLength(150)]
        public string Titulo { get; set; } = string.Empty;
        [Required(ErrorMessage = "Ingrese una descripción")]
        [StringLength(500)]
        public string Descripcion { get; set; } = string.Empty;
        [Required(ErrorMessage = "Selecciona un proyecto")]
        public int IdProyecto { get; set; }
        
        public int IdUsuarioCreador { get; set; }
        [Required(ErrorMessage = "Selecciona un usuario")]
        public int IdUsuarioAsignado { get; set; }
        [Required(ErrorMessage = "Seleccione un estado")]
        public int IdEstado { get; set; }
        [Required(ErrorMessage = "Seleccione una prioridad")]
        public int IdPrioridad { get; set; }
        [Required]
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaActualizacion { get; set; }
        public DateTime FechaLimite { get; set; }
        public DateTime? FechaCompletada { get; set; }

        public string Proyecto { get; set; } = string.Empty;
        public string Creador { get; set; } = string.Empty;
        public string Asignado { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public string Prioridad { get; set; } = string.Empty;
    }
}
