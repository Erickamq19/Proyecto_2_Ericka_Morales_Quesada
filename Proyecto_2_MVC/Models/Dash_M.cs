namespace Proyecto_2_MVC.Models
{
    public class Dash_M
    {
        public int Proyectos_Act { get; set; }
        public List<Tareas_Estados_M> Tareas_estado { get; set; } = new();
        public int Tareas_asig {  get; set; }
    }

    public class Tareas_Estados_M 
    {
        public string Estado { get; set; } = string.Empty;
        public int Cantidad {  get; set; }
    }
}
