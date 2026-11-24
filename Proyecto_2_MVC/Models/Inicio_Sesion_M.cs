using System.ComponentModel.DataAnnotations;
namespace Proyecto_2_MVC.Models
{
    public class Inicio_Sesion_M
    {
        [Required(ErrorMessage = "Ingrese su correo eletrónico")]
        [EmailAddress(ErrorMessage ="Ingrese el correo electrónico correctamente")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese la contraseña")]
        public string Contrasena { get; set; } = string.Empty;
    }
}
