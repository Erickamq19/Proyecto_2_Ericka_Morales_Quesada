namespace Proyecto_2_MVC.Models
{
    public class Index_Usuario
    {

        public List<Proyecto_M> Proyectos { get; set; } = new();

        public List<Tarea_M> Tareas { get; set; } = new();

        public List<Catalogo_M> Estados { get; set; } = new();

        public List<Catalogo_M> Prioridades { get; set; } = new();

        public List<Usuario_M> Usuarios { get; set; } = new();
    }
}
